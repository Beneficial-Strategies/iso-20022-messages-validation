#!/usr/bin/env python3
"""The rules a message is checked against, one row for each, found by walking the message down through everything it contains.

A message is checked by its validator and by the types of what it holds, and a reader does not care which does what: *the message must have a Header*, *the Header must have a
Function*, *the Function is one of eleven codes*, *the protocol version is at most 6 characters*, and so on, however deep. This reads the definition of the model (the interfaces of the messages,
components and choices; the primitives and the code sets beneath them) and the rules the validators add, and lists everything that is enforced, with the path from the message.

A choice lists every variant: only one is present in an instance, but each is enforced when it is. A collection is walked once (one item). A component that contains itself is walked once.
"""
import os, re, collections

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
PARENT = os.path.dirname(ROOT)

MEMBER = re.compile(r"((?:\s*\[[^\]]*\]\s*\n)*)\s*([\w.<>?, ]+?)\s+(\w+)\s*\{\s*get;\s*\}")
ATTR_STRINGLENGTH = re.compile(r"\[StringLength\((\d+)(?:,\s*MinimumLength\s*=\s*(\d+))?\)\]")
ATTR_MINLEN = re.compile(r"\[MinLength\((\d+)\)\]")
ATTR_MAXLEN = re.compile(r"\[MaxLength\((\d+)\)\]")
RULE = re.compile(r"^\s*// ── (\w+) ──", re.M)
HAND = re.compile(r"^\s*// (\w+): implemented by hand", re.M)
GAP = re.compile(r"^\s*// (\w+): (?:a known issue|never applies)", re.M)
DELEGATED = re.compile(r"^\s*// (\w+): (delegated to the caller|a guideline of the specification, delegated to the caller)", re.M)


def stacked(path):
    """a dotted path as a column of its own, one member to a line, each indented under the one before: a long path never widens a table. Every markdown table that shows a path uses this."""
    if not path:
        return "(message)"
    parts = path.split(".")
    return "<br>".join("<code>" + "&nbsp;" * i + ("." if i else "") + part + "</code>" for i, part in enumerate(parts))


LONG = 28   # an identifier longer than this, in a cell of prose, goes on a line of its own


def prose(text):
    """a sentence for a table cell: a long identifier in it (a type or a code set) goes on a line of its own, so that a name that cannot break never widens the column"""
    return re.sub(r"\b([A-Za-z][A-Za-z0-9]{%d,})\b" % LONG, lambda m: "<br><code>" + m.group(1) + "</code>", text)


def sorted_walk(top):
    """os.walk in a fixed order: a file system lists its files as it likes (macOS sorted, Linux not), and the order of the rows must not depend on it"""
    for d, dirs, files in os.walk(top):
        dirs.sort()
        files.sort()
        yield d, dirs, files


def read(p):
    with open(p, encoding="utf-8") as f:
        return f.read()


class Model:
    def __init__(self, messages_repo=None, primitives_repo=None, validators=None):
        self.messages_repo = messages_repo or os.path.join(PARENT, "iso-20022-messages")
        self.primitives_repo = primitives_repo or os.path.join(PARENT, "iso-20022-primitives")
        self.validators = validators or os.path.join(ROOT, "src", "Validation", "Validators")
        self.types = {}      # interface -> (kind, members, file)
        self.variants = collections.defaultdict(list)   # choice interface -> [variant interface names]
        self.prims = {}      # name -> facets
        self.codes = {}      # enum name -> number of values
        self.external = set()
        self.rules = collections.defaultdict(list)       # interface -> [rule names]
        self.multiplicity = collections.defaultdict(dict)  # interface -> member -> (min items, max items) as the validator states them
        self.required = collections.defaultdict(set)     # interface -> members the validator requires (NotNull, NotDefaultValue): a requirement with evidence
        self.currency = collections.defaultdict(set)     # interface -> members whose amount must have a currency
        self.gaps = collections.defaultdict(list)        # interface -> [rule names that cannot be checked on the message]
        self.delegated = collections.defaultdict(list)   # interface -> [(rule name, is a guideline)] given to the caller to judge
        self._load_interfaces()
        self._load_primitives()
        self._load_rules()
        self._alias_qualified()

    def _alias_qualified(self):
        """a message is kept under its area-qualified name too (two areas may have an interface of one name); where that is the same interface as the plain name, it has the same rules"""
        for key in list(self.types):
            if "." in key and not self.types[key][0] == "variant":
                plain = key.split(".", 1)[1]
                if plain in self.types and self.types[plain] is self.types[key]:
                    for table in (self.rules, self.gaps, self.delegated, self.multiplicity, self.required, self.currency):
                        if plain in table and key not in table:
                            table[key] = table[plain]

    def _members(self, text):
        out = []
        body = text.split("public interface", 1)[-1]
        for m in MEMBER.finditer(body.split("{", 1)[-1]):
            attrs, typ, name = m.group(1), m.group(2).strip(), m.group(3)
            nullable = typ.endswith("?")
            typ = typ.rstrip("?")
            coll = re.match(r"(?:IEnumerable|IReadOnlyList|IReadOnlyCollection|IList|ICollection)<(.+)>$", typ)
            if coll:
                typ = coll.group(1).rstrip("?")
            sl = ATTR_STRINGLENGTH.search(attrs)
            mn, mx = ATTR_MINLEN.search(attrs), ATTR_MAXLEN.search(attrs)
            out.append(dict(name=name, type=typ.split(".")[-1], nullable=nullable, collection=bool(coll),
                            length=(int(sl.group(2) or 0), int(sl.group(1))) if sl else None,
                            items=(int(mn.group(1)) if mn else None, int(mx.group(1)) if mx else None)))
        return out

    def _load_interfaces(self):
        base = os.path.join(self.messages_repo, "src", "Messages")
        for sub, kind in (("Components", "component"), ("Choices", "choice"), ("MessageDefinitions", "message")):
            for d, _, files in sorted_walk(os.path.join(base, sub)):
                for n in files:
                    if not (n.startswith("I") and n.endswith(".cs")):
                        continue
                    text = read(os.path.join(d, n))
                    m = re.search(r"public interface (I\w+)", text)
                    if not m:
                        continue
                    name = m.group(1)
                    k = "variant" if "IIsoChoiceVariant" in text else kind
                    key = name if k != "variant" else os.path.basename(d) + "." + name
                    if k == "variant":
                        self.variants["I" + os.path.basename(d)].append(key)
                    # an interface that two areas both have is kept once per area: the message definitions are the ones that collide
                    area = os.path.basename(d) if kind == "message" else None
                    key = (area + "." + name) if area and (area + "." + name) not in self.types and name in self.types else key
                    self.types[key] = (k, self._members(text), os.path.join(d, n))
                    if kind == "message":
                        self.types.setdefault(area + "." + name, self.types[key])

    def _load_primitives(self):
        base = os.path.join(self.primitives_repo, "src", "Primitives")
        for sub in ("SimpleTypes", "Amounts", "UserDefined"):
            for d, _, files in sorted_walk(os.path.join(base, sub)):
                for n in files:
                    if n.endswith(".cs"):
                        text = read(os.path.join(d, n))
                        facets = {}
                        for m in re.finditer(r"public const (?:int|decimal|string|long) (\w+)\s*=\s*([^;]+);", text):
                            facets[m.group(1)] = m.group(2).strip().strip('"')
                        for m in re.finditer(r'public static readonly \w+ (AllowedCharacters|Pattern|CorePattern)\s*=\s*([^;]+);', text):
                            facets[m.group(1)] = m.group(2).strip()
                        self.prims[n[:-3]] = facets
        for n in os.listdir(os.path.join(base, "Codesets")):
            if n.endswith(".cs"):
                text = read(os.path.join(base, "Codesets", n))
                if "enum " in text:
                    self.codes[n[:-3]] = len(re.findall(r"\[EnumMember\(", text))
                else:
                    self.external.add(n[:-3])

    def _load_rules(self):
        for d, _, files in sorted_walk(self.validators):
            for n in files:
                if n.endswith("Validator.cs") or n.endswith("Validator_.cs"):
                    text = read(os.path.join(d, n))
                    m = re.search(r"class \w+Validator_?\s*:\s*AbstractValidator<([\w.]*\bI\w+)>", text)
                    if m:
                        parts = m.group(1).split(".")
                        key = parts[-1]
                        keys = [key] + ([parts[-2] + "." + parts[-1]] if len(parts) > 1 else [])
                        mult = {}
                        for member in re.findall(r"RuleFor\(x => x\.(\w+)\)\.NotEmpty\(\)", text):
                            mult[member] = (1, mult.get(member, (1, None))[1])
                        for member, lo in re.findall(r"RuleFor\(x => x\.(\w+)\)\.MinimumItems\((\d+)\)", text):
                            mult[member] = (int(lo), mult.get(member, (None, None))[1])
                        for member, hi in re.findall(r"RuleFor\(x => x\.(\w+)\)\.MaximumItems\((\d+)\)", text):
                            mult[member] = (mult.get(member, (None, None))[0], int(hi))
                        required = set(re.findall(r"RuleFor\(x => x\.(\w+)\)\.(?:NotNull|NotDefaultValue)\(\)", text))
                        currency = set(re.findall(r"RuleFor\(x => \(string\)x\.(\w+)!\.Currency\)\.NotEmpty\(\)", text))
                        for k in keys:
                            self.currency[k] |= currency
                            self.multiplicity[k].update(mult)
                            self.required[k] |= required
                            self.rules[k].extend(RULE.findall(text) + HAND.findall(text))
                            self.gaps[k].extend(GAP.findall(text))
                            self.delegated[k].extend((n, w.startswith("a guideline")) for n, w in DELEGATED.findall(text))


def facet_rows(model, typ, member):
    """what the type of a member enforces of its value"""
    rows = []
    f = model.prims.get(typ)
    if typ in model.codes:
        rows.append(("code", f"is one of the {model.codes[typ]} values of {typ}" if model.codes[typ] != 1 else f"is the only value of {typ}"))
    elif typ in model.external:
        rows.append(("code", f"is a code of the external code set {typ}"))
    elif f is not None or typ in model.prims:
        f = f or {}
        length = member["length"]
        lo, hi = (length if length else (int(f["MinLength"]) if "MinLength" in f else None, int(f["MaxLength"]) if "MaxLength" in f else None))
        if hi is not None:
            rows.append(("length", f"is {lo}–{hi} characters" if lo != hi else f"is {hi} characters"))
        if "Pattern" in f or "CorePattern" in f:
            rows.append(("format", f"matches the pattern of {typ}"))
        if "AllowedCharacters" in f:
            rows.append(("format", f"has only the characters {typ} allows"))
        if "TotalDigits" in f:
            rows.append(("format", f"has at most {f['TotalDigits']} digits, {f.get('FractionDigits', '0')} after the decimal point"))
        if ("MinValue" in f or "MaxValue" in f) and "999999999999999999" not in f.get("MaxValue", ""):   # the range of a long is the type's, not a rule
            rows.append(("range", f"is {f.get('MinValue', '')}…{f.get('MaxValue', '')}"))
        if not rows:
            rows.append(("format", f"is a valid {typ}"))
    else:
        length = member["length"]
        if length:
            rows.append(("length", f"is {length[0]}\u2013{length[1]} characters" if length[0] != length[1] else f"is {length[1]} characters"))
        else:
            rows.append(("format", f"is a valid {typ}"))
    return rows


def walk(model, interface, path, stack, out):
    kind, members, _ = model.types[interface]
    for rule in model.rules.get(interface, []) if kind != "variant" else []:
        out.append((path, "rule", f"specification rule {rule}"))
    for rule in model.gaps.get(interface, []) if kind != "variant" else []:
        out.append((path, "gap", f"specification rule {rule}: cannot be checked on the message"))
    for rule, guideline in model.delegated.get(interface, []) if kind != "variant" else []:
        out.append((path, "delegated", f"{'guideline' if guideline else 'specification rule'} {rule}: given to the caller to judge"))
    if kind == "choice":
        variants = model.variants.get(interface, [])
        out.append((path, "choice", "exactly one of: " + ", ".join(v.split(".")[0] if False else v.split(".")[-1][1:] for v in variants)))
        for v in variants:
            walk(model, v, path + "." + v.split(".")[-1][1:], stack, out)
        return
    for mem in members:
        p = path + "." + mem["name"] if path else mem["name"]
        if not mem["nullable"] and not mem["collection"]:
            if mem["name"] in model.required.get(interface, ()):
                out.append((p, "required", "is required"))
            elif mem["type"] in model.codes:
                # the type cannot be null, but an unset code is the first code of the set: nothing tells the two apart, so the requirement is not enforced
                out.append((p, "gap", "is not enforced as required: an unset code reads as the first code of the set"))
            else:
                out.append((p, "required", "is required (by the type: it cannot be null)"))
        if mem["collection"]:
            vlo, vhi = model.multiplicity.get(interface, {}).get(mem["name"], (None, None))
            lo, hi = vlo, vhi   # what the validator states: the MinLength and MaxLength attributes of the interface are not enforced by anything
            if lo:
                out.append((p, "items", f"has at least {lo} item{'s' if lo != 1 else ''}"))
            if hi:
                out.append((p, "items", f"has at most {hi} items"))
        t = mem["type"]
        if mem["name"] in model.currency.get(interface, ()):
            # the validator requires the currency of an amount that is there
            out.append((p + ".Currency", "required", "is required"))
        if t in model.types and model.types[t][0] in ("component", "choice"):
            if t in stack:
                out.append((p, "recursive", f"contains {t} again (not walked further)"))
            else:
                walk(model, t, p, stack | {t}, out)
        else:
            for kind2, text in facet_rows(model, t, mem):
                out.append((p, kind2, text))


def message_rows(model, interface):
    out = []
    walk(model, interface, "", {interface}, out)
    return out


if __name__ == "__main__":
    import sys
    m = Model()
    iface = sys.argv[1]
    rows = message_rows(m, iface)
    print(len(rows), "rows")
    for r in rows[: int(sys.argv[2]) if len(sys.argv) > 2 else 40]:
        print(" | ".join(r))
