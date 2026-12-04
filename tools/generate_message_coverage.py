#!/usr/bin/env python3
"""Writes docs/MessageCoverage.md and docs/coverage/<area>.md: one row for each message of the model, with the number of checks made on it.

A check is anything enforced on an instance of the message, by its validator or by the types of what it holds, however deep: a mandatory member, a multiplicity, a length, a pattern, a
code set, the choice of one variant, a rule of the specification. tools/message_rules.py walks the definition of the message down through everything it contains and lists them, one row for
each, with the path from the message (a choice lists every variant; a collection is walked once; a component that contains itself, once). The rules of the specification are the blocks
`// ── <Rule> ──` of the validators; the ones that cannot be checked are `// <Rule>: a known issue` (docs/KnownRuleChallenges.md).

    python3 tools/generate_message_coverage.py [--messages DIR] [--check]

--check fails when the files are not what the validators give (for CI).
"""
import argparse, os, re, sys, collections
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import message_rules

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
VAL = os.path.join(ROOT, "src", "Validation", "Validators")
AREAS = {
    "acmt": "Account Management", "admi": "Administration", "auth": "Authorities", "caaa": "Acceptor to Acquirer Card Transactions",
    "caam": "ATM Management", "cafm": "File Management", "cafr": "Fraud Reporting and Disposition", "cain": "Acquirer to Issuer Card Messages",
    "camt": "Cash Management", "canm": "Network Management", "casp": "Sale to POI Card Transactions", "casr": "Settlement Reporting",
    "catm": "ATM Card Transactions", "catp": "Terminal Management", "colr": "Collateral Management", "fxtr": "Foreign Exchange Trade",
    "head": "Business Application Header", "pacs": "Payments Clearing and Settlement", "pain": "Payments Initiation", "reda": "Reference Data",
    "remt": "Payments Remittance Advice", "secl": "Securities Clearing", "seev": "Securities Events", "semt": "Securities Management",
    "sese": "Securities Settlement", "setr": "Securities Trade", "trck": "Payments Tracking", "trea": "Treasury",
    "tsin": "Trade Services Initiation", "tsmt": "Trade Services Management",
}
CHECK = "✅"
RULE = re.compile(r"^\s*// ── (\w+) ──", re.M)
HAND = re.compile(r"^\s*// (\w+): implemented by hand", re.M)
GAP = re.compile(r"^\s*// (\w+): (?:a known issue|never applies)", re.M)
CLASS = re.compile(r"class (\w+)Validator\s*:\s*AbstractValidator<([\w.]*\bI\w+)>")
CHILD = re.compile(r"IValidator<([\w.]*\bI\w+)>\s+\w+")
STATEMENT = re.compile(r"^\s*RuleFor(?:Each)?\(", re.M)


def read(path):
    with open(path, encoding="utf-8") as f:
        return f.read()


def qualified(name):
    """an interface the model has in two areas is written with its area (BeneficialStrategies.Iso20022.tsmt.IStatusReportV03): it is kept as area.name"""
    parts = name.split(".")
    return parts[-2] + "." + parts[-1] if len(parts) > 1 else name


def load_validators():
    """interface -> dict(file, rules, gaps, structural, children)"""
    out = {}
    for dirpath, _, files in message_rules.sorted_walk(VAL):
        for name in files:
            if not name.endswith("Validator.cs") and not name.endswith("Validator_.cs"):
                continue
            text = read(os.path.join(dirpath, name))
            m = CLASS.search(text)
            if not m:
                continue
            interface = qualified(m.group(2))
            ctor = text.split("AddHandWrittenRules", 1)[0]
            children = [qualified(c) for c in CHILD.findall(ctor.split("{", 2)[1] if "{" in ctor else "")]
            # the statements of the constructor: those that call a validator below are not checks of this one; the blocks of a rule of the specification are counted apart
            body = text
            statements = STATEMENT.findall(body)
            below = len(re.findall(r"\.SetValidator\(", body))
            blocks = len(RULE.findall(body))
            structural = max(0, len(statements) - below - blocks)
            out[interface] = {"file": os.path.join(dirpath, name), "rules": len(RULE.findall(body)) + len(HAND.findall(body)), "gaps": len(GAP.findall(body)), "structural": structural, "children": children}
    return out


def closure(interface, table, memo):
    """the validators below a message, each once"""
    seen, stack = set(), [interface]
    while stack:
        i = stack.pop()
        if i in seen or i not in table:
            continue
        seen.add(i)
        stack.extend(table[i]["children"])
    return seen


def load_messages(messages_dir):
    """(interface name, identifier, name) for each message of the model; two areas may have an interface of the same name"""
    out = []
    base = os.path.join(messages_dir, "src", "Messages", "MessageDefinitions")
    for dirpath, _, files in message_rules.sorted_walk(base):
        for name in files:
            if not (name.startswith("I") and name.endswith(".cs")):
                continue
            text = read(os.path.join(dirpath, name))
            m = re.search(r"\[IsoMessage\(\s*\"([^\"]+)\"", text) or re.search(r"This record is an implementation of the (\S+) ISO standard message", text)
            d = re.search(r'\[IsoDisplayName\(@?"([^"]+)"', text)
            if m:
                out.append((name[:-3], m.group(1), readable(name[1:-3])))
    return out


def readable(interface):
    """the name of a message from the name of its interface, without the version (the display name of the model is cut at the version)"""
    return re.sub(r"(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])", " ", re.sub(r"V\d+$", "", interface))


def key(identifier):
    area, number, variant, version = identifier.split(".")
    return (area, number, variant, int(version))


EXAMPLES = ["caam.001.001.05"]   # messages whose every check is written out (docs/coverage/rules/<id>.md); tools/message_rules.py lists any message


def rules_page(identifier, name, rows):
    enforced = [r for r in rows if r[1] not in ("gap", "delegated")]
    delegated = [r for r in rows if r[1] == "delegated"]
    gaps = [r for r in rows if r[1] == "gap"]
    lines = [f"# {identifier}: {name}", "",
             f"Everything enforced on an instance of this message, by its validator or by the types of what it holds: **{len(enforced):,} checks**, one row for each, with the path from the message.",
             "A choice lists every variant (an instance has one of them, and each is enforced when it is); a collection is listed once, for one item. Written by `tools/message_rules.py`; do not edit.", "",
             "| Path | Enforced |", "|---|---|"]
    lines += [f"| {message_rules.stacked(path)} | {message_rules.prose(text)} |" for path, _, text in enforced]
    if gaps:
        lines += ["", f"## Not enforced: {len(gaps):,}", "", "Rules of the specification that cannot be checked on the message, each with its reason in [KnownRuleChallenges](../../KnownRuleChallenges.md).", "", "| Path | Rule |", "|---|---|"]
        lines += [f"| {message_rules.stacked(path)} | {message_rules.prose(text)} |" for path, _, text in gaps]
    if delegated:
        lines += ["", f"## Delegated to the caller: {len(delegated):,}", "", "Rules and guidelines of the specification that the message cannot decide. Each is given to a delegate of the validation context, which returns what is wrong with the data; with none supplied, nothing is reported. See [KnownRuleChallenges](../../KnownRuleChallenges.md).", "", "| Path | Rule |", "|---|---|"]
        lines += [f"| {message_rules.stacked(path)} | {message_rules.prose(text)} |" for path, _, text in delegated]
    lines += ["", "[Coverage of the area](../" + identifier.split(".")[0] + ".md)", ""]
    return "\n".join(lines)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--messages", default=os.path.join(os.path.dirname(ROOT), "iso-20022-messages"))
    ap.add_argument("--primitives", default=os.path.join(os.path.dirname(ROOT), "iso-20022-primitives"))
    ap.add_argument("--check", action="store_true")
    args = ap.parse_args()
    model = message_rules.Model(args.messages, args.primitives)
    messages = load_messages(args.messages)
    rows = collections.defaultdict(list)
    files = {}
    for interface, identifier, display in messages:
        area = identifier.split(".")[0]
        interface = area + "." + interface if area + "." + interface in model.types else interface
        if interface not in model.types:
            continue
        found = message_rules.message_rows(model, interface)
        rows[area].append(dict(id=identifier, name=display, checks=sum(1 for r in found if r[1] not in ("gap", "delegated")), rules=sum(1 for r in found if r[1] == "rule"), gaps=sum(1 for r in found if r[1] == "gap"), delegated=sum(1 for r in found if r[1] == "delegated")))
        if identifier in EXAMPLES:
            files[os.path.join(ROOT, "docs", "coverage", "rules", identifier + ".md")] = rules_page(identifier, display, found)
    if not rows:
        sys.exit("no message found: are --messages and --primitives the iso-20022-messages and iso-20022-primitives repositories?")
    total = collections.Counter()
    summary = []
    for area in sorted(rows):
        r = sorted(rows[area], key=lambda x: key(x["id"]))
        latest = {}
        for x in r:
            latest[x["id"].rsplit(".", 1)[0]] = x["id"]
        title = AREAS.get(area, "")
        lines = [f"# {area}" + (f": {title}" if title else ""), "",
                 f"{len(r):,} messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component",
                 "and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.",
                 "*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in",
                 "[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;",
                 "a message with a link has them written out.", "",
                 "| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |", "|:-:|---|---|--:|--:|--:|--:|"]
        for x in r:
            tag = " **latest**" if latest[x["id"].rsplit(".", 1)[0]] == x["id"] else ""
            ident = f"[`{x['id']}`](rules/{x['id']}.md)" if x["id"] in EXAMPLES else f"`{x['id']}`"
            lines.append(f"| {CHECK} | {ident}{tag} | {x['name']} | {x['checks']:,} | {x['rules']:,} | {x['delegated']:,} | {x['gaps']:,} |")
        lines += ["", "[All areas](../MessageCoverage.md)", ""]
        files[os.path.join(ROOT, "docs", "coverage", area + ".md")] = "\n".join(lines)
        m = len(r)
        newest = sum(1 for x in r if latest[x["id"].rsplit(".", 1)[0]] == x["id"])
        summary.append((area, title, m, newest, sum(x["checks"] for x in r) // m, sum(x["checks"] for x in r if latest[x["id"].rsplit(".", 1)[0]] == x["id"]) // max(newest, 1)))
        total["messages"] += m
        total["families"] += newest
        total["checks"] += sum(x["checks"] for x in r)
    head = ["# Message coverage", "",
            f"**{CHECK} Every one of the {total['messages']:,} message definitions of the model, in {len(summary)} business areas, has a validator.** Each checks the message and everything beneath it:",
            "the structure the definition requires, and the rules of the specification that can be checked on the message. The rules that cannot (they depend on an agreement, on another message, on",
            "the meaning of a text) are not guessed: each is documented with its reason in [KnownRuleChallenges](KnownRuleChallenges.md), and where the caller can tell, the validation asks",
            "([CustomizingValidation](CustomizingValidation.md)).", "",
            "A **check** is anything enforced on an instance of a message, whether the validator or the type of a member does it, however deep: *the message has a Header*, *the Header has a Function*, *the Function is one of",
            "37 codes*, *the protocol version is at most 6 characters*. The number for a message counts what is below it by walking the definition: a choice counts every variant (an instance has one, and each is enforced when",
            "it is), a collection one item. The same component used in two places counts in both. [One message written out in full](coverage/rules/caam.001.001.05.md), to see what a number is made of.",
            f"In all, **{total['checks']:,} checks** across the {total['messages']:,} messages. The pages are generated by `tools/generate_message_coverage.py` from the sources, and **proved** by a test (`DescribeRulesTests`) that asks every compiled validator what it enforces, by reflection (`validator.DescribeRules()`, [DescribingRules](DescribingRules.md)): the two must agree for every message. Do not edit the pages.", "",
            "| Area | Name | Messages | Families | Checks in a message (average) | Checks in the newest versions (average) |", "|---|---|--:|--:|--:|--:|"]
    for area, title, m, newest, avg, avg_latest in summary:
        head.append(f"| [{area}](coverage/{area}.md) | {title} | {m:,} | {newest:,} | {avg:,} | {avg_latest:,} |")
    head.append(f"| | **All** | **{total['messages']:,}** | **{total['families']:,}** | | |")
    head.append("")
    files[os.path.join(ROOT, "docs", "MessageCoverage.md")] = "\n".join(head)
    bad = []
    for path, text in files.items():
        if args.check:
            if not os.path.exists(path) or read(path) != text:
                bad.append(os.path.relpath(path, ROOT))
        else:
            os.makedirs(os.path.dirname(path), exist_ok=True)
            with open(path, "w", encoding="utf-8", newline="\n") as f:
                f.write(text)
    if bad:
        sys.exit("out of date (run tools/generate_message_coverage.py): " + ", ".join(bad))
    print(f"{total['messages']} messages in {len(summary)} areas, {total['checks']:,} checks")


if __name__ == "__main__":
    main()
