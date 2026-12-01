#!/usr/bin/env python3
"""
Behavioural cases for the rules that are read from prose (translations/), made from the IR and checked against the generated validators.

    python3 reading_cases.py --ir DIR --out DIR      (DIR of --ir is what `generate_validators.py --ir` wrote)

For each translated rule, on a few of the types that carry it, a set of small objects is made (a tree of what is present, absent or
what value, over just the elements the rule names) and, for each, what the rule says of it: valid or not. The verdict comes from
`evaluate` below, which reads the rule in the IR on the tree directly, with the decisions of the README (absence over a
collection is "no item has it", presence over [*] is "every item has it, and there is one", an absent value is not equal to a
value and is different from it). It does not share a line with the C# the generator writes, so the cases tell whether the C# does
what the reading says. They do not tell whether the reading is what the text means: for that, `cases.md` lists each rule's
text, its reading and a few of the cases in words, to be read against the text.

    cases.json   what oracle_tests/ReadingCasesTests.cs.txt runs: {"type", "area", "rule", "text", "cases": [{"tree", "valid"}]}
    cases.md     the rules, their readings and examples, for a person to review
    skipped.tsv  the rules that have no cases, and why

A tree is {"Member": value}: a nested tree for a component, a list of trees for a collection, and for a value either its text
(a literal of the rule), "$present" (any valid value), "$other" (a valid value that is not "$present"), "$not:a|b" (a valid value that
is none of a and b) or "$absent". "@Currency" names the currency of an amount.
"""
import argparse
import glob
import json
import os
import random
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
CASES_PER_RULE = 60
TYPES_PER_READING = 2
AGG = re.compile(r"^(sum of|number (?:of )?occurrences (?:of )?) ?(/?[\w/\[\]\*@]+)$", re.I)
SUB = re.compile(r"^substring\(")
SUBSTRING = re.compile(r"^substring\((.+),\s*(\d+),\s*(\d+)\)$")
NUMS = ["0", "1", "2", "3", "4", "5"]
SUPPORTED = {"Presence", "Absence", "EqualToValue", "DifferentFromValue", "EqualToNode", "DifferentFromNode", "SameInAll", "AllDifferent", "CountEquals"}


class Skip(Exception):
    pass


def segs(path):
    out = []
    for p in [p for p in path.strip("/").split("/") if p]:
        m = re.match(r"^(@?\w+)(?:\[(\*|\d+)\])?$", p)
        if not m:
            raise Skip(f"path segment {p}")
        out.append((m.group(1), m.group(2)))
    return out


class Graph:
    """the types of the IR: members with their cardinality"""

    def __init__(self, ir_dir):
        # a message of the same name in two business areas is keyed "Name.area" (the file name of --ir); everything else by its name
        self.types = {}
        for f in sorted(glob.glob(os.path.join(ir_dir, "*.json"))):
            d = json.load(open(f, encoding="utf-8"))
            d["key"] = os.path.basename(f)[: -len(".json")]
            self.types[d["key"]] = d

    def member(self, tname, name):
        for m in self.types.get(tname, {}).get("members", []):
            if m["name"] == name:
                return m
        return None

    def is_choice(self, tname):
        return tname.endswith("Choice")


def triples(sec):
    """the rules of a section as (operator, left, right), the right being None when it is not there"""
    return [(r[0], r[1], r[2] if len(r) > 2 else None) for r in sec["rules"]]


def is_coll(m):
    return m["max"] != "1"


# ----------------------------------------------------------------------------- the rule on a tree (the reference reading)

ABSENT = None


def evaluate(rule, tree, graph, root):
    """does the rule hold on the tree? `root` is the name of the type of the tree"""

    def present(v):
        return v is not ABSENT

    def lookup(node, tname, name):
        m = graph.member(tname, name) if not name.startswith("@") else None
        v = node.get(name, ABSENT) if isinstance(node, dict) else ABSENT
        if v == "$absent":
            v = ABSENT
        return v, (m["type"] if m else None), (is_coll(m) if m else False)

    def walk(node, tname, path, leaf):
        """leaf(value, is_collection) over the path; [*] is all, [n] the n-th, a collection without an index is any"""
        def rec(cur, ctype, rest):
            if not rest:
                return leaf(cur, False)
            (name, idx), tail = rest[0], rest[1:]
            v, t, coll = lookup(cur, ctype, name)
            if coll:
                items = v if isinstance(v, list) else []
                if idx == "*":
                    return all(rec(i, t, tail) for i in items)
                if idx is not None:
                    n = items[int(idx) - 1] if len(items) >= int(idx) else ABSENT
                    return leaf(n, False) if not tail else rec(n, t, tail)
                if not tail:
                    return leaf(items, True)
                return any(rec(i, t, tail) for i in items)
            return rec(v, t, tail)

        return rec(node, tname, segs(path))

    def is_present(v, coll):
        return len(v) > 0 if coll else present(v)

    def every_item(tname, path):
        out, ctype = [], tname
        for name, idx in segs(path):
            if name.startswith("@"):
                out.append(name)
                continue
            m = graph.member(ctype, name)
            out.append(f"{name}[*]" if is_coll(m) and idx is None else name + (f"[{idx}]" if idx else ""))
            ctype = m["type"]
        return "/" + "/".join(out)

    def single(node, tname, path):
        cur, ctype = node, tname
        for name, idx in segs(path):
            v, t, coll = lookup(cur, ctype, name)
            if coll:
                if idx is None or idx == "*":
                    raise Skip("a collection on the right of a comparison")
                items = v if isinstance(v, list) else []
                v = items[int(idx) - 1] if len(items) >= int(idx) else ABSENT
            cur, ctype = v, t
        return cur

    def values_of(node, tname, path):
        out = []

        def rec(cur, ctype, rest):
            if not rest:
                out.append(cur)
                return
            (name, idx), tail = rest[0], rest[1:]
            v, t, coll = lookup(cur, ctype, name)
            if coll:
                for i in (v if isinstance(v, list) else []):
                    rec(i, t, tail)
            else:
                rec(v, t, tail)

        rec(node, tname, segs(path))
        return out

    def number(v):
        t = text(v)
        try:
            return None if t is None else float(t)
        except ValueError:
            return None

    def single_collection(node, tname, path):
        """the items of the collection at a path without indexes (the first segment is the collection)"""
        cur, ctype = node, tname
        for name, idx in segs(path):
            v, t, coll = lookup(cur, ctype, name)
            if coll:
                return v if isinstance(v, list) else []
            cur, ctype = v, t
        return []

    def text(v):
        return None if v is ABSENT or isinstance(v, (dict, list)) else str(v)

    def boolean(node, tname, op, left, right):
        if op == "Presence":
            every = walk(node, tname, left, lambda v, c: is_present(v, c))
            if "[*]" in left:
                return every and walk(node, tname, left.replace("[*]", ""), lambda v, c: is_present(v, c))
            return every
        if op == "Absence":
            return walk(node, tname, every_item(tname, left), lambda v, c: not is_present(v, c))
        if op in ("EqualToValue", "DifferentFromValue"):
            neg = op == "DifferentFromValue"
            agg = AGG.match(right or "")
            if agg:
                what, p = agg.groups()
                if what.lower().startswith("number"):
                    rhs = float(len(single_collection(node, tname, p)))
                else:
                    (c, _), (m_, _) = segs(p)
                    rhs = float(sum(number(i.get(m_)) or 0 for i in single_collection(node, tname, c) if isinstance(i, dict)))
                def cmp(v, c):
                    n = number(v)
                    return (n is not None and n == rhs) != neg
                return walk(node, tname, left, cmp)
            sub = SUBSTRING.match(left)
            if sub:
                path, a, n_ = sub.group(1), int(sub.group(2)), int(sub.group(3))
                def cmp(v, c):
                    t = text(v)
                    part = None if t is None or a > len(t) else t[a - 1:a - 1 + n_]
                    return (part is not None and part.lower() == right.lower()) != neg
                return walk(node, tname, path, cmp)
            if re.search(r"\s", right or ""):
                raise Skip("a phrase")
            def cmp(v, c):
                t = text(v)
                eq = t is not None and t.lower() == right.lower()
                return not eq if neg else eq
            return walk(node, tname, left, cmp)
        if op in ("EqualToNode", "DifferentFromNode"):
            r = text(single(node, tname, right))
            def cmp(v, c):
                return (text(v) == r) if op == "EqualToNode" else (text(v) != r)
            return walk(node, tname, left, cmp)
        if op == "CountEquals":
            return len([v for v in values_of(node, tname, left) if v is not ABSENT]) == int(right)
        if op == "SameInAll":
            vals = values_of(node, tname, left) + (values_of(node, tname, right) if right else [])
            return len({text(v) for v in vals if text(v) is not None}) <= 1
        if op == "AllDifferent":
            vals = [text(v) for v in values_of(node, tname, left) + (values_of(node, tname, right) if right else [])]
            vals = [v for v in vals if v is not None]
            return len(set(vals)) == len(vals)
        raise Skip(f"operator {op}")

    def section(node, tname, sec):
        parts = [boolean(node, tname, t, l, r) for t, l, r in triples(sec)]
        return all(parts) if sec.get("connector", "AND") == "AND" else any(parts)

    def rule_holds(r):
        cond = section(tree, root, r["when"]) if r.get("when") else None
        if r.get("each"):
            (name, _), = segs(r["each"])
            m = graph.member(root, name)
            items = tree.get(name) if isinstance(tree.get(name), list) else []
            def one(item):
                inner = section(item, m["type"], r["must"])
                if r.get("eachWhen"):
                    return (not section(item, m["type"], r["eachWhen"])) or inner
                return inner
            body = all(one(i) for i in items)
            return body if cond is None else (not cond) or body
        body = section(tree, root, r["must"])
        return body if (r.get("kind") == "SimpleRule" or cond is None) else (not cond) or body

    return all(rule_holds(r) for r in rule)


# ----------------------------------------------------------------------------- the atoms of a rule, and the trees over them


def atoms(rule, graph, root):
    """the paths the rule reads, as a trie: {member: {"ends": bool, "lits": set, "node": bool, "children": {...}, "max_index": n}}"""
    trie = {}

    def add(path, lit=None, compared=False, nums=None, counts=None, vals=None):
        cur = trie
        ctype = root
        ss = segs(path)
        for i, (name, idx) in enumerate(ss):
            if name.startswith("@"):
                if i != len(ss) - 1:
                    raise Skip("an attribute that is not last")
                e = cur.setdefault(name, {"ends": False, "lits": set(), "children": {}, "max_index": 0, "type": None, "coll": False, "min": 1, "cmp": False, "nums": None, "counts": None, "vals": None, "choice": False})
                e["ends"] = True
                e["cmp"] = e["cmp"] or compared
                if lit is not None:
                    e["lits"].add(lit)
                return
            m = graph.member(ctype, name)
            if m is None:
                raise Skip(f"{ctype} has no member {name}")
            e = cur.setdefault(name, {"ends": False, "lits": set(), "children": {}, "max_index": 0, "type": m["type"], "coll": is_coll(m), "min": int(m["min"]), "cmp": False, "nums": None, "counts": None, "vals": None,
                                              "choice": graph.is_choice(m["type"] or "")})
            if i == len(ss) - 1:
                e["cmp"] = e["cmp"] or compared
                e["nums"] = nums or e["nums"]
                e["counts"] = counts or e["counts"]
                e["vals"] = vals or e["vals"]
            if idx and idx.isdigit():
                e["max_index"] = max(e["max_index"], int(idx))
            if i == len(ss) - 1:
                e["ends"] = True
                if lit is not None:
                    e["lits"].add(lit)
            cur, ctype = e["children"], m["type"]

    def prefixed(r, path):
        return (r["each"] + "[*]" + path) if r.get("each") else path

    for r in rule:
        for key in ("must", "when", "eachWhen"):
            sec = r.get(key)
            if not sec:
                continue
            under = r.get("each") if key != "when" else None
            for op, left, right in triples(sec):
                if op not in SUPPORTED:
                    raise Skip(f"operator {op}")
                if op in ("EqualToValue", "DifferentFromValue") and re.search(r"\s", right or "") and not AGG.match(right or ""):
                    raise Skip("a phrase")
                full = (lambda p: (under + "[*]" + p) if under else p)
                agg = AGG.match(right or "") if op in ("EqualToValue", "DifferentFromValue") else None
                sub = SUBSTRING.match(left) if op in ("EqualToValue", "DifferentFromValue") else None
                if agg:
                    what, p = agg.groups()
                    add(full(left), nums=NUMS)
                    if what.lower().startswith("number"):
                        add("/" + p.lstrip("/"), counts=[0, 1, 2, 3])
                    else:
                        c, m_ = p.strip("/").split("/")
                        add(f"/{c}/{m_}", nums=["1", "2", "3"], counts=[0, 1, 2])
                elif sub:
                    path, a, n_ = sub.group(1), int(sub.group(2)), int(sub.group(3))
                    add(full(path), vals=["x" * (a - 1) + right + "zz", "x" * (a - 1) + "q" * n_ + "zz", "ab"[: max(0, a - 1)] or "a"])
                elif op in ("EqualToValue", "DifferentFromValue"):
                    add(full(left), lit=right)
                else:
                    cmp = op in ("EqualToNode", "DifferentFromNode", "SameInAll", "AllDifferent")
                    add(full(left), compared=cmp)
                    if right and cmp:
                        add(full(right), compared=True)
    return trie


def member_node(e, graph, rng):
    """the content of one occurrence of a member that has elements under it: a choice is one of its alternatives"""
    if not e["choice"]:
        return gen_node(e["children"], graph, rng)
    variants = [m["name"] for m in graph.types.get(e["type"], {}).get("members", [])]
    options = list(e["children"]) + (["$none_of"] if any(v not in e["children"] for v in variants) else [])
    pick = rng.choice(options)
    if pick == "$none_of":
        return {"$none_of": sorted(e["children"])}
    return gen_node({pick: e["children"][pick]}, graph, rng)


def gen_node(trie, graph, rng):
    """a random tree over the trie"""
    node = {}
    for name, e in trie.items():
        optional = e["min"] == 0
        if e["coll"]:
            counts = e["counts"] or (([0] if optional else []) + [1, 2] + ([e["max_index"]] if e["max_index"] > 2 else []))
            node[name] = [member_node(e, graph, rng) if e["children"] else leaf_value(e, rng, allow_absent=False) for _ in range(rng.choice(counts))]
            continue
        if name.startswith("@"):
            node[name] = leaf_value(e, rng, allow_absent=False)
        elif e["children"]:
            if optional and rng.random() < 0.3:
                node[name] = "$absent"
            else:
                node[name] = member_node(e, graph, rng)
        else:
            node[name] = leaf_value(e, rng, allow_absent=optional)
    return node


def leaf_value(e, rng, allow_absent):
    if e.get("nums") or e.get("vals"):
        return rng.choice((["$absent"] if allow_absent else []) + list(e["nums"] or e["vals"]))
    lits = sorted(e["lits"])
    dom = (["$absent"] if allow_absent else []) + (lits + ([] if {"true", "false"} <= {l.lower() for l in lits} else ["$not:" + "|".join(lits)]) if lits else ["$present", "$other"] if e["cmp"] else ["$present"])
    return rng.choice(dom)


def pick_reading(rec, graph, tname):
    """the first reading of the translation (the rules, then the alternatives) whose paths the type has"""
    t = rec["translation"]
    for i, cand in enumerate([t["rules"]] + [a["rules"] for a in t.get("alternatives", [])]):
        try:
            trie = atoms(cand, graph, tname)
        except Skip as s:
            last = s
            continue
        return i, cand, trie
    raise last


def describe(tree, indent=""):
    parts = []
    for k, v in tree.items():
        if isinstance(v, dict):
            parts.append(f"{k}: " + "{" + describe(v) + "}")
        elif isinstance(v, list):
            parts.append(f"{k}: [" + "; ".join("{" + describe(i) + "}" if isinstance(i, dict) else str(i) for i in v) + "]")
        else:
            parts.append(f"{k}={v}")
    return ", ".join(parts)


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--ir", required=True)
    ap.add_argument("--out", required=True)
    args = ap.parse_args()
    graph = Graph(args.ir)
    os.makedirs(args.out, exist_ok=True)

    d_type = {k: d["type"] for k, d in graph.types.items()}
    chosen = {}  # (rule, text, reading index) -> [(type, area, rec, candidate, trie)]
    skipped = []
    for tname, d in sorted(graph.types.items()):
        for rec in d["rules"]:
            t = rec.get("translation")
            if rec["expression"] is not None or rec["guideline"] or not t or not t.get("rules") or t.get("known_issue") or t.get("hand"):
                continue
            try:
                i, cand, trie = pick_reading(rec, graph, tname)
                evaluate(cand, {}, graph, tname)  # the reference reads every operator of it
            except Skip as s:
                skipped.append((f"{tname}.{rec['name']}", str(s)))
                continue
            key = (rec["name"], rec["text"], i)
            if len(chosen.setdefault(key, [])) < TYPES_PER_READING:
                chosen[key].append((tname, d.get("area"), rec, cand, trie))

    out, md, n_cases = [], ["# Behavioural cases of the rules read from the prose", ""], 0
    for (rname, text, ridx), lst in sorted(chosen.items()):
        for tname, area, rec, cand, trie in lst:
            rng = random.Random(f"{tname}.{rname}")
            trees, seen = [], set()
            for _ in range(CASES_PER_RULE * 4):
                tr = gen_node(trie, graph, rng)
                k = json.dumps(tr, sort_keys=True)
                if k in seen:
                    continue
                seen.add(k)
                try:
                    valid = evaluate(cand, tr, graph, tname)
                except Skip as s:
                    skipped.append((f"{tname}.{rname}", str(s)))
                    trees = []
                    break
                trees.append({"tree": tr, "valid": valid})
                if len(trees) >= CASES_PER_RULE:
                    break
            if not trees:
                continue
            out.append({"type": d_type[tname], "area": area, "rule": rname, "text": text, "cases": trees})
            n_cases += len(trees)
            ok = sum(1 for c in trees if c["valid"])
            md += [f"## {tname}.{rname}", "", f"> {text}", "", f"Reading: {rec['translation'].get('reading') or ''}", "",
                   f"{len(trees)} cases: {ok} valid, {len(trees) - ok} not.", ""]
            for want in (True, False):
                for c in [c for c in trees if c["valid"] == want][:3]:
                    md.append(f"* {'valid' if want else 'NOT valid'}: {describe(c['tree'])}")
            md.append("")
    json.dump(out, open(os.path.join(args.out, "cases.json"), "w", encoding="utf-8"), indent=0)
    open(os.path.join(args.out, "cases.md"), "w", encoding="utf-8").write("\n".join(md) + "\n")
    with open(os.path.join(args.out, "skipped.tsv"), "w", encoding="utf-8") as fh:
        for a, b in sorted(set(skipped)):
            fh.write(f"{a}\t{b}\n")
    print(f"{len(out)} rule/type pairs, {n_cases} cases; {len(set(skipped))} skipped (see skipped.tsv)")


if __name__ == "__main__":
    main()
