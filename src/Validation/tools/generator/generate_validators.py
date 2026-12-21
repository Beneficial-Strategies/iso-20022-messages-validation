#!/usr/bin/env python3
"""
Prototype generator: C# FluentValidation validators for ISO 20022 interfaces, from the specification.

    python3 generate_validators.py --census DIR --message pacs.008.001.14 --out DIR
                                   [--messages PATH] [--primitives PATH] [--validators PATH]

Inputs: the pages of the specification (see README.md: the members of every type with their
multiplicities, and the constraints with their RuleDefinition expressions), and the interfaces of
iso-20022-messages (the names and types of the members, to write each path as C# that compiles).
Output: one .cs file per type in the reach of the message, RuleOps.cs and CodeLists.cs (the few
helpers the rules read through), and report.json (what was generated, what could not be).

Rule semantics (the reading of the RuleDefinition language used here, to be checked against the hand-written validators):
  * SimpleRule: mustBe always holds. ComplexRule: if onCondition holds, mustBe holds.
  * the connector (AND/OR) of a section joins its BooleanRules.
  * Presence / Absence of a path: the element (or, for a collection, any element) is there / is not.
  * a path with [*]: the BooleanRule must hold for every occurrence; [1]: the first occurrence.
  * the paths are the element names, as the interfaces name their members; @Currency is the Currency of an amount.
"""
import argparse
import hashlib
import glob
import json
import os
import re
import sys
from collections import OrderedDict

import rules_ir as ri
from rules_ir import XSI, norm, parse_rule, text_key  # noqa: F401  (re-exported: the tests and rule_coverage.py read them here)

HERE = os.path.dirname(os.path.abspath(__file__))
REPO_ROOT = os.path.abspath(os.path.join(HERE, "..", "..", "..", ".."))
# Set by main(): the pages of the specification, and the repositories the model is read from.
CENSUS = None
PACKAGE = False  # --package: files for the package (its namespaces and folders), not the prototype's flat folder in namespace Gen
PKG_NS = "BeneficialStrategies.Iso20022.Messages.Validation"
COPYRIGHT = "// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library."
MSGS = None
PRIM = None
RULES_DIRS = []  # where the hand-written rules (<Type>Validator.Rules.cs) are
VAL = os.path.join(REPO_ROOT, "src", "Validation", "Validators") + os.sep


# ----------------------------------------------------------------------------- inputs
def load_census():
    idx = {}
    for p in ("msg", "cc", "mc"):
        for f in sorted(glob.glob(os.path.join(CENSUS, f"{p}_*.json"))):
            for e in json.load(open(f, encoding="utf-8"))["data"]["children"]:
                idx[e["id"]] = e
    return idx


def parse_props(text):
    """the members of an interface file: name -> (type text without ?, nullable, collection)"""
    props = OrderedDict()
    for line in text.splitlines():
        line = line.strip()
        pm = re.match(r"^([\w<>\.\?, ]+?)\s+(\w+)\s*\{\s*get;\s*\}$", line)
        if pm and not line.startswith("["):
            t, name = pm.group(1).strip(), pm.group(2)
            nullable = t.endswith("?")
            t = t.rstrip("?")
            coll = re.match(r"(?:IEnumerable|IReadOnlyList|IReadOnlyCollection|IList|ICollection)<(.+)>$", t)
            if coll:
                t, coll = coll.group(1).rstrip("?"), True
            props[name] = (t, nullable, bool(coll))
    return props


def load_interfaces():
    """interface name -> OrderedDict(member -> (type text without ?, nullable, collection))"""
    out = {}
    for f in glob.glob(MSGS + "**/I*.cs", recursive=True):
        s = open(f, encoding="utf-8").read()
        m = re.search(r"public interface (I\w+)", s)
        if not m:
            continue
        props = parse_props(s)
        out[m.group(1)] = props
    return out


def grep_names(root, pattern):
    import subprocess

    r = subprocess.run(f'grep -rhoE "{pattern}" {root}', shell=True, capture_output=True, text=True).stdout
    return set(re.findall(r"(?:struct|enum) (\w+)", r))


def enum_members(name):
    if PRIM is None:
        return None
    for f in glob.glob(PRIM + f"Codesets/{name}.cs"):
        with open(f, encoding="utf-8") as fh:
            s = fh.read()
        body = s[s.index("enum " + name):]
        return set(re.findall(r"^\s*(\w+)\s*(?:=|,)", body, re.M))
    return None


def enum_values(name):
    """the code (the value in the XML) -> the name of the member, for an enum of the primitives"""
    if PRIM is None:
        return {}
    for f in glob.glob(PRIM + f"Codesets/{name}.cs"):
        with open(f, encoding="utf-8") as fh:
            s = fh.read()
        body = s[s.index("enum " + name):]
        return dict(re.findall(r'\[EnumMember\(Value = "([^"]+)"\)\][\s\S]*?^\s*(\w+)\s*(?:=|,)', body, re.M))
    return {}


def open_codes():
    """The code types whose values come from outside the model (IIsoExternalCode): a value is checked against a registry."""
    out = set()
    for f in glob.glob(PRIM + "Codesets/*.cs"):
        with open(f, encoding="utf-8") as fh:
            if "IIsoExternalCode" in fh.read():
                out.add(os.path.basename(f)[:-3])
    return out


def hand_validators():
    """validated interface name -> (validator class, namespace folder)"""
    out = {}
    for f in glob.glob(VAL + "*/*.cs"):
        s = open(f, encoding="utf-8").read()
        m = re.search(r"class (\w+)\s*:\s*(?:ExternalCodeset)?AbstractValidator<([\w\.]+)>", s)
        if m:
            out[m.group(2).split(".")[-1]] = (m.group(1), os.path.basename(os.path.dirname(f)))
    return out


# ----------------------------------------------------------------------------- the model
class Model:
    def __init__(self):
        self.idx = load_census()
        self.ifaces = load_interfaces()
        self.structs = grep_names(PRIM + " " + MSGS, r"(readonly )?(partial )?struct \w+")
        self.enums = grep_names(PRIM, r"enum \w+")
        self.hand = hand_validators()
        self.ext_codes = open_codes()

    def kind(self, t):
        if t.startswith("V|"):
            return "class"  # a choice variant (see Gen.variant)
        if t in self.ext_codes:
            return "extcode"
        if t in self.ifaces:
            return "choice" if not self.ifaces[t] and self.is_choice(t) else "iface"
        if t in self.enums or t.endswith("Code") and t not in self.structs:
            return "enum" if t in self.enums else "struct"
        if t in self.structs:
            return "struct"
        if t == "bool":
            return "bool"
        return "class"  # amounts, rates (records)

    def is_choice(self, t):
        return os.path.exists(MSGS + f"Choices/{t}.cs")


# ----------------------------------------------------------------------------- rules (IR)
class Unsupported(Exception):
    pass


# Misspellings in the specification's own expressions (the member of the model is spelled correctly). Each is a mistake of the
# data, not a different element; the list is the whole of what the data has, found by generating every expression.
RULE_KINDS = {}      # the rules of this run by name, and the settings each reads: "rule" (a severity only), "coexistence", "occurrence", "misplaced"
RULE_CONFLICTS = []  # a name that two readings give different kinds: the settings of a rule must be of one type
RESERVED_MEMBERS = {"Default", "Rule", "SettingsOf", "WithRules", "SetAllSeverity", "WithCoexistence", "WithOccurrenceKey", "WithMisplacedValueFilter", "WithAgreement", "WithBilateralAgreements", "WithSupplementaryDataCheck", "WithRuleJudgement", "WithGuidelineCheck", "WithCustomValidations", "CustomValidations", "CustomProperties", "SetCustomProperty", "GetCustomProperty", "TryGetCustomProperty",
                    "WithMessageUpdater", "UpdateContextForMessage", "EqualityContract", "Equals", "GetHashCode", "ToString", "GetType", "Deconstruct", "MemberwiseClone"}
SEVERITY = "ISeverityChangesRuleBehavior"
# the settings a rule of each kind has: the record, and the interfaces it implements (what a rule reads is told by its interfaces, not by its class: a rule may have a record of its own, declared in
# rule-types.json, and be swept by the same methods)
DELEGATES = ["IDelegatedRuleChangesRuleBehavior", "IGuidelineChangesRuleBehavior"]  # every rule can be given to the caller, so every settings record has them (they are members of RuleSettings)
RULE_SETTINGS = {
    "rule": ("RuleSettings", [SEVERITY, *DELEGATES]),
    "delegated": ("RuleSettings", [SEVERITY, *DELEGATES]),
    "coexistence": ("CoexistenceRuleSettings", [SEVERITY, "ICoexistenceWith15022ChangesRuleBehavior", *DELEGATES]),
    "occurrence": ("OccurrenceRuleSettings", [SEVERITY, "IOccurrenceKeyChangesRuleBehavior", *DELEGATES]),
    "misplaced": ("MisplacedValueRuleSettings", [SEVERITY, "IMisplacedValueReportingChangesRuleBehavior", *DELEGATES]),
    "agreement": ("AgreementRuleSettings", [SEVERITY, "IAgreementChangesRuleBehavior", *DELEGATES]),
    "supplementary": ("SupplementaryDataRuleSettings", [SEVERITY, "ISupplementaryDataChangesRuleBehavior", *DELEGATES]),
    "guideline": ("GuidelineRuleSettings", [SEVERITY, *DELEGATES]),
}
RULE_SETTINGS_TYPES = {k: v[0] for k, v in RULE_SETTINGS.items()}
# one method of IsoValidationContext for each capability: (name, parameter, interface, assignment, what it does)
SWEEPS = [
    ("SetAllSeverity", "RuleSeverity severity", SEVERITY, "Severity = severity",
     "every rule that has settings has <paramref name=\"severity\"/>: <see cref=\"RuleSeverity.None\"/> turns them all off, <see cref=\"RuleSeverity.Warning\"/> makes every failure a warning"),
    ("WithCoexistence", "bool enabled", "ICoexistenceWith15022ChangesRuleBehavior", "Iso15022CoexistenceEnabled = enabled",
     "the coexistence of ISO 15022 and ISO 20022 is (or is not) in force for every rule that implements <see cref=\"ICoexistenceWith15022ChangesRuleBehavior\"/>"),
    ("WithOccurrenceKey", "Func<OccurrenceCandidate, object?> key", "IOccurrenceKeyChangesRuleBehavior", "OccurrenceKey = key",
     "<paramref name=\"key\"/> says when two items are the same occurrence, for every rule that implements <see cref=\"IOccurrenceKeyChangesRuleBehavior\"/>"),
    ("WithMisplacedValueFilter", "Func<MisplacedValueCandidate, bool> report", "IMisplacedValueReportingChangesRuleBehavior", "ReportMisplacedValue = report",
     "a misplaced value is reported only where <paramref name=\"report\"/> says so, for every rule that implements <see cref=\"IMisplacedValueReportingChangesRuleBehavior\"/>"),
    ("WithAgreement", "Func<AgreementCandidate, IEnumerable<string>> check", "IAgreementChangesRuleBehavior", "CheckAgreement = check",
     "<paramref name=\"check\"/> returns what is wrong with the use of an element that must be agreed (nothing when it was), for every rule that implements <see cref=\"IAgreementChangesRuleBehavior\"/>"),
    ("WithRuleJudgement", "Func<DelegatedRuleCandidate, IEnumerable<string>> judge", "IDelegatedRuleChangesRuleBehavior", "JudgeRule = judge",
     "<paramref name=\"judge\"/> judges the object of every rule that the message cannot decide and returns what is wrong with it, for every rule that implements <see cref=\"IDelegatedRuleChangesRuleBehavior\"/>"),
    ("WithGuidelineCheck", "Func<GuidelineCandidate, IEnumerable<GuidelineViolation>> check", "IGuidelineChangesRuleBehavior", "CheckGuideline = check",
     "<paramref name=\"check\"/> says where the data departs from a guideline, for every rule that implements <see cref=\"IGuidelineChangesRuleBehavior\"/>"),
    ("WithBilateralAgreements", "bool enabled", "IAgreementChangesRuleBehavior", "BilateralAgreementsEnabled = enabled",
     "bilateral agreements are (or are not) in force for every rule that implements <see cref=\"IAgreementChangesRuleBehavior\"/>: where they are not, data that is allowed only by agreement is not allowed"),
    ("WithSupplementaryDataCheck", "Func<SupplementaryDataCandidate, IEnumerable<string>> check", "ISupplementaryDataChangesRuleBehavior", "CheckSupplementaryData = check",
     "<paramref name=\"check\"/> judges each block of supplementary data and returns its errors, for every rule that implements <see cref=\"ISupplementaryDataChangesRuleBehavior\"/>"),
]


def rule_identifier(name):
    """The name of a rule of the specification as an identifier. The specification has one with a trailing space ("BeneficialOwnerBreakdownRequestRule ") and one that is a sentence
    ("Securities lending and Transaction Amount"): the space is dropped, and each word of a sentence starts with a capital letter (SecuritiesLendingAndTransactionAmount)."""
    n = name.strip()
    return n if n.isidentifier() else "".join(w[:1].upper() + w[1:] for w in re.split(r"\W+", n) if w)


def inject_rule_settings(lines):
    """Every rule of the specification reads all of its state from the member of the state of the validation that has its name (ctx.Iso().<Rule>): the rule is turned off by its severity,
    and says there what else it reads. The lines of a rule that is a lambda get the first two lines."""
    out, i = [], 0
    while i < len(lines):
        out.append(lines[i])
        if lines[i] == "RuleFor(x => x).Custom((x, ctx) =>" and i + 1 < len(lines) and lines[i + 1] == "{":
            out.append("{")
            j, m = i + 2, None
            while j < len(lines) and lines[j] != "});":
                m = m or re.search(r'ctx\.Report\("(\w+)"', lines[j])
                j += 1
            if m is None:
                raise SystemExit("a rule that is a lambda has no failure of its own to name: " + " | ".join(l.strip()[:150] for l in lines[i:i + 6]))
            note_kind(m.group(1), "rule")
            if RULE_KINDS[m.group(1)] != "rule":  # a rule with something to control reads the member of its name; a rule with nothing reads nothing
                out.append(f"    var rule = ctx.Iso().{m.group(1)};")
                out.append("    if (rule.Severity == RuleSeverity.None) return;")
            i += 2
            continue
        i += 1
    return out


RANK = {"rule": 0, "guideline": 1, "delegated": 2}  # the kinds that have only what every rule has: a rule that is delegated to the caller has a member, a rule that has nothing to control has none


def note_kind(cname, kind):
    """a rule reads the settings of a kind (see RULE_KINDS). The kinds of RANK give way to a kind of settings of their own, and to one another in that order (a rule that is a guideline
    in one type and delegated in another is delegated: its default is an error); two kinds of settings of their own for one name are a conflict."""
    old = RULE_KINDS.get(cname)
    if old is None or old == kind:
        RULE_KINDS[cname] = kind
    elif old in RANK and kind in RANK:
        RULE_KINDS[cname] = max(old, kind, key=RANK.get)
    elif old in RANK:
        RULE_KINDS[cname] = kind
    elif kind not in RANK:
        RULE_CONFLICTS.append((cname, old, kind))


NAME_FIELDS = True  # a generated rule names the field of each test that fails (issue 100); False writes the plain Must
SPEC_TYPOS = {
    "ReversedInterbankSttlementAmount": "ReversedInterbankSettlementAmount",
    "ReturnedInterbankSttlementAmount": "ReturnedInterbankSettlementAmount",
}


def property_of(path):
    """a path of a rule (/Debtor/Name, /Items[*]/Amount, /Items[1]/Amount) as FluentValidation names the property: Debtor.Name, Items[*].Amount, Items[0].Amount
    (the specification counts from 1)"""
    out = []
    for name, idx in segs(path):
        out.append(name.lstrip("@") + ("" if idx is None else "[*]" if idx == "*" else f"[{int(idx) - 1}]"))  # @Currency is the Currency of an amount
    return ".".join(out)


def segs(path):
    parts = [p for p in path.strip("/").split("/") if p]
    out = []
    for p in parts:
        m = re.match(r"^(@?\w+)(?:\[(\*|\d+)\])?$", p)
        if not m:
            raise Unsupported(f"path segment '{p}'")
        out.append((SPEC_TYPOS.get(m.group(1), m.group(1)), m.group(2)))
    return out


class Gen:
    def __init__(self, model):
        self.m = model
        self.uid = 0
        self.lists = {}
        self.check_names = {}  # the lists of names that a check reads, kept once in a file of their own (see the "check" readings)
        self.ext_used = set()
        self.in_condition = False  # section() is generating the condition of a rule (see boolean())
        self.vacuous_ok = False  # a rule whose condition names an element the type does not have never applies (see build())
        self.lenient_variants = False  # see rows_of(): a translation may name alternatives of a choice that an older version of the type lacks
        self.lenient_codes = False  # see boolean(): a translation may name codes that an older version of the type lacks

    def var(self):
        self.uid += 1
        return f"i{self.uid}"

    # ---- member access; returns (type, nullable, collection)
    def member(self, cur, itype, name):
        if itype.startswith("V|"):
            if itype.split("|")[2]:  # the alternative holds a Value: its members are the Value's
                itype = itype.split("|")[2]
            else:  # the alternative is a group of elements
                props = self.variant_props(itype)
                if name in props:
                    return props[name]
                raise Unsupported(f"{itype.split('|')[1]} has no member {name}")
        props = self.m.ifaces.get(itype)
        if props is not None and name in props:
            return props[name]
        for esc in ("_", "Value"):
            if props is not None and name + esc in props:
                return props[name + esc]
        v = self.variant(itype, name)
        if v is not None:
            return v
        raise Unsupported(f"{itype} has no member {name}")

    def variant(self, itype, name):
        """A choice is an interface with one variant interface per alternative (Choices/<Choice>/I<Name>.cs). An alternative has a
        `Value` (the thing the alternative holds) or, when the alternative is a group of elements, members of its own. The path of a
        rule names the alternative; it is `cur as Variant`."""
        if not self.m.is_choice(itype):
            return None
        f = MSGS + f"Choices/{itype[1:]}/I{name}.cs"
        if not os.path.exists(f):
            return None
        with open(f, encoding="utf-8") as fh:
            vm = re.search(r"^\s*([\w<>\.\?]+)\s+Value\s*\{\s*get;", fh.read(), re.M)
        return (f"V|{itype[1:]}.I{name}|{vm.group(1).rstrip('?') if vm else ''}", True, False)

    def variant_props(self, token):
        """the members of an alternative that has no Value"""
        choice, vname = token.split("|")[1].split(".")
        with open(MSGS + f"Choices/{choice}/{vname}.cs", encoding="utf-8") as fh:
            return parse_props(fh.read())

    def access(self, cur, ctype, name, t):
        """the C# expression of member `name` of `cur`"""
        if t.startswith("V|"):
            return f"({cur} as BeneficialStrategies.Iso20022.Choices.{t.split('|')[1]})"
        if ctype.startswith("V|"):
            return f"{cur}?.Value?.{name}" if ctype.split("|")[2] else f"{cur}?.{name}"
        cprops = self.m.ifaces.get(ctype) or {}
        for esc in ("_", "Value"):
            if name not in cprops and name + esc in cprops:
                name += esc  # see emit_type: the model's rename of a member named like its type
                break
        return f"{cur}?.{name}"

    def unwrap(self, e, t):
        """a variant compared with a value is compared by its Value"""
        if t.startswith("V|") and t.split("|")[2]:
            return f"{e}?.Value", t.split("|")[2]
        return e, t

    def rows_of(self, x, itype, path, with_row=False, lit=None):
        """the rows of the occurrences of a collection at the start of the path, as C# for (property name, value) pairs where the name says which row
        (TaxRelatedRate[2].RateType.Code), or None when the path is not one collection and then single elements (the rule then names no row)"""
        ss = segs(path)
        name, idx = ss[0]
        if idx != "*" or name.startswith("@"):
            return None
        t, _, coll = self.member(x, itype, name)
        if not coll:
            return None
        v = self.var()
        ctype = t
        for k_, (n, _i) in enumerate(ss[1:], 1):
            if n.startswith("@"):
                if k_ != len(ss) - 1:
                    return None
                continue  # the Currency of an amount, last
            try:
                ctype, _, c = self.member(v, ctype, n)
            except Unsupported as u:
                if self.lenient_variants and "has no member" in str(u):
                    return []  # the choice of this version of the type does not have the alternative: it is never there, and has no rows
                raise
            if c:
                return None
        rest = [n for n, _i in ss[1:]]
        value = f"{self.values_of(v, t, '/' + '/'.join(rest))}.FirstOrDefault()" if rest else v
        if lit is not None:
            # the row counts when its value is the literal (a code of the rule): the value of the row is then only that it counts
            value = f'({self.boolean(v, t, "EqualToValue", "/" + "/".join(rest), lit)}) ? "yes" : null'
        label = name + '[" + n + "]' + "".join("." + n.lstrip("@") for n in rest)
        return f'({self.access(x, itype, name, t)} ?? []).Select(({v}, n) => ("{label}", (object?)({value}){", n" if with_row else ""}))'

    def walk(self, root_var, root_type, path, leaf):
        """Writes `leaf(expr, type, collection)` over the path with [*] as all(...)."""
        ss = segs(path)

        def rec(cur, ctype, rest, first):
            if not rest:
                return leaf(cur, ctype, False)
            (name, idx), tail = rest[0], rest[1:]
            if name == "@Currency":
                return leaf(f"{cur}?.Currency", "ActiveCurrencyCode", False)
            if name.startswith("@"):
                raise Unsupported(f"attribute {name}")
            t, nullable, coll = self.member(cur, ctype, name)
            acc = self.access(cur, ctype, name, t)
            if coll:
                if idx == "*":
                    v = self.var()
                    inner = rec(v, t, tail, False)
                    return f"({acc} ?? []).All({v} => {inner})"
                if idx is not None:
                    v = self.var()
                    first_el = f"{acc}?.Skip({int(idx) - 1}).FirstOrDefault()"
                    if not tail:
                        return leaf(first_el, t, False)
                    return rec(first_el, t, tail, False)
                if not tail:
                    return leaf(acc, t, True)
                v = self.var()
                inner = rec(v, t, tail, False)
                return f"({acc} ?? []).Any({v} => {inner})"
            return rec(acc, t, tail, False)

        return rec(root_var, root_type, ss, True)

    def expr_of(self, root_var, root_type, path):
        """a single (unquantified) value expression and its type"""
        ss = segs(path)
        cur, ctype = root_var, root_type
        for name, idx in ss:
            if name == "@Currency":
                return f"{cur}?.Currency", "ActiveCurrencyCode"
            t, nullable, coll = self.member(cur, ctype, name)
            cur = self.access(cur, ctype, name, t)
            if coll:
                if idx is not None and idx.isdigit():
                    cur = f"{cur}?.Skip({int(idx) - 1}).FirstOrDefault()"  # the first item (or n-th)
                elif idx is not None:
                    raise Unsupported("every item on the right of a comparison")
            ctype = t
        return cur, ctype

    def present(self, e, t, coll):
        if coll:
            return f"({e}?.Any() ?? false)"
        if self.m.kind(t) in ("struct", "extcode", "enum") and re.match(r"^i\d+$", e):
            return f"RuleOps.Has({e})"  # an element of a collection of structs: it cannot be compared with null
        nth = re.match(r"^(.*)\?\.Skip\((\d+)\)\.FirstOrDefault\(\)$", e)
        if nth and self.m.kind(t) in ("struct", "extcode"):
            # the n-th item of a collection of structs: past the end it is the default of the struct, which is not null
            return f"({nth.group(1)}?.Skip({nth.group(2)}).Any() ?? false)"
        return f"{e} is not null"

    def every_item(self, x, itype, path):
        """the path with [*] on each collection that has no index"""
        out, ctype = [], itype
        for name, idx in segs(path):
            if name.startswith("@"):
                out.append(name)
                continue
            t, nullable, coll = self.member(x, ctype, name)
            out.append(f"{name}[*]" if coll and idx is None else name + (f"[{idx}]" if idx else ""))
            ctype = t
        return "/" + "/".join(out)

    def values_of(self, x, itype, path):
        """all the values at a path, as an IEnumerable<object?>: [*] (or a collection) spreads into its items"""
        cur, ctype, many = x, itype, False
        for name, idx in segs(path):
            if name == "@Currency":
                return f"{cur}.Select(v => (object?)v?.Currency)" if many else f"new object?[] {{ {cur}?.Currency }}"
            if name.startswith("@"):
                raise Unsupported(f"attribute {name}")
            t, nullable, coll = self.member(cur, ctype, name)
            if not many:
                acc = self.access(cur, ctype, name, t)
                cur, many = (f"({acc} ?? [])", True) if coll else (acc, False)
            else:
                v = self.var()
                inner = self.access(v, ctype, name, t)
                cur = f"{cur}.SelectMany({v} => {inner} ?? [])" if coll else f"{cur}.Select({v} => {inner})"
            ctype = t
        return cur if many else f"new object?[] {{ {cur} }}"

    # ---- BooleanRule -> bool expression over x
    def boolean(self, x, itype, typ, left, right, rx=None, ritype=None):
        if typ in ("Presence", "Absence"):
            if typ == "Presence":
                every = self.walk(x, itype, left, lambda e, t, c: self.present(e, t, c))
                if "[*]" in left:
                    # "A[*]/B is present" is that every item has a B, and that there is an item: with none, B is not present
                    return f"({every}) && ({self.walk(x, itype, left.replace('[*]', ''), lambda e, t, c: self.present(e, t, c))})"
                return every
            # "absent" is that no occurrence has it: every collection on the way is read as [*] when the path does not say
            return self.walk(x, itype, self.every_item(x, itype, left), lambda e, t, c: f"!({self.present(e, t, c)})")
        if typ == "IsBranchOf":
            # (ours) the institution at the first path is a branch of the one at the second: see RuleOps.IsBranchOf
            return f"RuleOps.IsBranchOf({self.expr_of(x, itype, left)[0]}, {self.expr_of(x, itype, right)[0]})"
        if typ == "CountEquals":
            # (ours) the number of occurrences at the path is the number on the right
            return f"{self.values_of(x, itype, left)}.Count(v => (object?)v is not null) == {int(right)}"
        if typ == "StartsWithOne":
            # (ours) the text at the path starts with one of the prefixes on the right (separated by commas), compared exactly (message identifiers)
            prefixes = ", ".join('"' + cs_str(q.strip()) + '"' for q in right.split(","))
            return self.walk(x, itype, left, lambda e, t, c: f"RuleOps.StartsWithAny({self.unwrap(e, t)[0]}, {prefixes})")
        if typ == "SumAtMost":
            # (ours) the sum of the values at the path (over the occurrences of a collection) is not greater than the number on the right
            rows = self.rows_of(x, itype, left, True)
            if rows is None or rows == []:
                raise Unsupported(f"a sum over {left}: not a collection followed by single elements")
            return f"RuleOps.SumOver({rows}, {int(right)}).Count() == 0"
        if typ == "AtMostOne":
            # (ours) at most one occurrence is there among the paths (left, and right: more paths, separated by commas; "path=CODE" counts the items whose value is CODE)
            parts = [self.rows_of(x, itype, q.partition("=")[0], True, q.partition("=")[2] or None) for q in [left] + (right.split(",") if right else [])]
            if None in parts:
                raise Unsupported(f"at most one over {left}: not a collection followed by single elements")
            parts = [q for q in parts if q != []]
            if not parts:
                raise Unsupported(f"none of the alternatives {left} is in the type")
            return "RuleOps.AtMostOne(" + ".Concat(".join(parts[:1] + [q + ")" for q in parts[1:]]) + ")"
        if typ == "NotZero":
            # (ours) the number at the path, when there is one, is not zero (compared as a number: 0, 0.0 and 0.00 are all zero)
            return self.walk(x, itype, left, lambda e, t, c: f"RuleOps.Number({e}) != 0m")
        if typ == "EqualsSum":
            # (ours) the value at the path is the sum of the terms on the right ("+path" is added, "-path" subtracted); see RuleOps.IsSum
            terms = ", ".join(f"({'-1' if q.startswith('-') else '1'}, (object?){self.expr_of(x, itype, q[1:])[0]})" for q in right.split(","))
            return f"RuleOps.IsSum({self.expr_of(x, itype, left)[0]}, {terms})"
        if typ == "AllDifferent":
            # (ours) the values at the path, and at the second one if there is one, are all different from each other (an absent value is not one)
            both = self.values_of(x, itype, left) + (f".Concat({self.values_of(x, itype, right)})" if right else "")
            return f"RuleOps.AllDifferent({both})"
        if typ == "SameInAll":
            # (not one of the specification's rule types) the values at the path, and at the second one if there is one, are one value
            both = self.values_of(x, itype, left) + (f".Concat({self.values_of(x, itype, right)})" if right else "")
            return f"RuleOps.AllSame({both})"
        if typ in ("EqualToNode", "DifferentFromNode"):
            rexpr, rtype = self.expr_of(x if rx is None else rx, itype if rx is None else ritype, right)  # rx: the object the right path is read from, when it is not the one of the left
            op = "==" if typ == "EqualToNode" else "!="
            return self.walk(x, itype, left, lambda e, t, c: f"{self.unwrap(e, t)[0]} {op} {self.unwrap(rexpr, rtype)[0]}")
        if typ in ("EqualToValue", "DifferentFromValue"):
            neg = typ == "DifferentFromValue"
            agg = re.match(r"^(sum of|number (?:of )?occurrences (?:of )?) ?(/?[\w/\[\]\*@]+)$", right or "", re.I)
            if agg:
                what, p = agg.groups()
                if what.lower().startswith("number"):
                    if "[*]" in p:
                        # (a reading) a path that goes through collections: the number of occurrences over all of them
                        rhs = f"{self.values_of(x, itype, p)}.Count(v => (object?)v is not null)"
                    else:
                        rhs = f"(({self.expr_of(x, itype, p)[0]}) ?? []).Count()"
                else:
                    ss = segs(p)
                    ct, _, coll = self.member(x, itype, ss[0][0])
                    if not coll or len(ss) != 2:
                        raise Unsupported(f"aggregate {right}")
                    et, _, _ = self.member("t", ct, ss[1][0])
                    sel = f"t?.{ss[1][0]}" + ("?.Amount" if self.m.kind(et) == "class" else "")
                    rhs = f"({x}?.{ss[0][0]} ?? []).Sum(t => (decimal?){sel})"
                lhs_body = self.walk(x, itype, left, lambda e, t, c: f"RuleOps.Number({e}) {'!=' if neg else '=='} {rhs}")
                return lhs_body
            lit = right
            sub = re.match(r"^substring\((.+),\s*(\d+),\s*(\d+)\)$", left)
            if sub and not re.search(r"\s", lit or ""):
                path, a, n = sub.groups()
                return self.walk(x, itype, path, lambda e, t, c: f"{'!' if neg else ''}RuleOps.IsText(RuleOps.Substring({self.unwrap(e, t)[0]}, {a}, {n}), \"{lit}\")")
            if re.search(r"\s", lit or ""):
                # The data has a few expressions whose "value" is a phrase ("Branch of DebtorAgent"): they describe a rule
                # instead of stating it, and compared literally they would refuse every message. Not generated; reported.
                raise Unsupported(f"the expression compares with a phrase, '{lit}', which describes the rule rather than expressing it")
            def cmp(e, t, c):
                if c:
                    # a collection (a list of codes): "equals" holds when some item equals, "differs from" when no item equals
                    v = self.var()
                    return f"({e} ?? []).{'All' if neg else 'Any'}({v} => {cmp(v, t, False)})"
                e, t = self.unwrap(e, t)
                k = self.m.kind(t)
                if k == "enum":
                    mem = enum_members(t)
                    name = lit
                    if mem is not None and lit not in mem:
                        name = enum_values(t).get(lit)  # the data writes the code (ISSU), the model names the member
                        if name is None and self.lenient_codes:
                            # the rule lists codes of the newest code set; an older version of the type does not have all of them,
                            # and a code that the type cannot hold is never the value (so "equals" is false, "differs from" is true)
                            return "true" if neg else "false"
                        if name is None:
                            raise Unsupported(f"{lit} is not a member of {t}")
                    return f"{e} {'!=' if neg else '=='} {t}.{name}"
                return f"{'!' if neg else ''}RuleOps.IsText({e}, \"{lit}\")"
            every = self.walk(x, itype, left, cmp)
            if self.in_condition and not neg and "[*]" in left:
                return self.at_least_one(x, itype, left, cmp, every)
            return every
        if typ in ("WithInList", "NotWithInList"):
            code = right
            members = enum_members(code)
            if members is None:
                raise Unsupported(f"list {code} is not an enum")
            self.lists[code] = sorted(members)
            leaf = lambda e, t, c: f"RuleOps.InList({self.unwrap(e, t)[0]}, CodeLists.{code})"
            body = self.walk(x, itype, left, leaf)
            if self.in_condition and typ == "WithInList" and "[*]" in left:
                body = self.at_least_one(x, itype, left, leaf, body)
            return body if typ == "WithInList" else f"!({body})"
        raise Unsupported(f"rule type {typ}")

    def at_least_one(self, x, itype, left, leaf, every):
        """The condition of a rule that says a value is (one of) the code(s), over `[*]`, holds when every occurrence has it, and there is one:
        `All` alone is true of a collection with no item, and the rule would then apply to every message that leaves the collection out
        ("If InstructionForCreditorAgent/Code contains CHQB" refused every transaction that has no instruction). The same guard as Presence."""
        return f"({every}) && ({self.walk(x, itype, left.replace('[*]', ''), leaf)})"

    def section(self, x, itype, sec, cond=False):
        """cond: the section is the condition ("if ...") of a rule, not its consequence; see the guard in boolean()"""
        conn, brs = sec
        was, self.in_condition = self.in_condition, cond
        try:
            parts = [self.boolean(x, itype, t, l, r) for t, l, r in brs]
        finally:
            self.in_condition = was
        if len(parts) == 1:
            return parts[0]
        j = " && " if conn == "AND" else " || "
        return j.join(f"({p})" for p in parts)

    def english(self, sec):
        conn, brs = sec
        w = {"Presence": "{} is present", "Absence": "{} is absent", "EqualToNode": "{} equals {r}", "DifferentFromNode": "{} differs from {r}",
             "IsBranchOf": "{} is a branch of {r}", "SameInAll": "{} is one value in all items (with {r})", "AllDifferent": "{} are all different", "AtMostOne": "at most one of {} {r} is there", "StartsWithOne": "{} starts with one of {r}", "SumAtMost": "the sum of {} is at most {r}", "NotZero": "{} is not zero", "EqualsSum": "{} equals the sum of {r}", "CountEquals": "{} occurs {r} time(s)", "EqualToValue": "{} equals {r}", "DifferentFromValue": "{} differs from {r}", "WithInList": "{} is in {r}", "NotWithInList": "{} is not in {r}"}
        s = [w[t].format(l.strip("/").replace("/", "."), r=(r or "")) for t, l, r in brs]
        return (" " + conn.lower() + " ").join(s)


def cs_str(s):
    return s.replace("\\", "\\\\").replace('"', '\\"')


# ----------------------------------------------------------------------------- emitting
def spec_rule_attributes(rule_lines):
    """the rules of the specification a validator checks and those it does not, as attributes of its class, which reflection can read (a rule is a lambda, which it cannot).
    They are read from the lines the generator wrote for each rule, so what the class says is what the code does."""
    out = []
    i = 0
    while i < len(rule_lines):
        line = rule_lines[i]
        nxt = rule_lines[i + 1] if i + 1 < len(rule_lines) else ""
        m = re.match(r"^// \u2500\u2500 (\w+) \u2500\u2500", line)
        if m:
            out.append(f'[SpecificationRule("{m.group(1)}", "{cs_str(nxt[3:].strip())}")]')
        else:
            m = re.match(r"^// (\w+): (a known issue .*?, not checked: (.*)|delegated to the caller \(docs/KnownRuleChallenges.md\), not decided by the message: (.*)|a guideline of the specification, delegated to the caller:|never applies to this type: (.*?)(?: \(docs.*)?\.?|implemented by hand .*|NOT IMPLEMENTED.*)$", line)
            if m:
                name, rest = m.group(1), m.group(2)
                text = cs_str(nxt[3:].strip()) if nxt.startswith("//") else ""
                if rest.startswith("implemented by hand"):
                    out.append(f'[SpecificationRule("{name}", "{text}")]')
                elif rest.startswith("delegated"):
                    out.append(f'[DelegatedSpecificationRule("{name}", "{text}", "{cs_str(m.group(4))}")]')
                elif rest.startswith("a guideline"):
                    out.append(f'[DelegatedSpecificationRule("{name}", "{text}", "a guideline of the specification: advice, not a condition", true)]')
                elif rest.startswith("a known issue"):
                    out.append(f'[UncheckedSpecificationRule("{name}", "{text}", "{cs_str(m.group(3))}")]')
                elif rest.startswith("never applies"):
                    out.append(f'[UncheckedSpecificationRule("{name}", "{text}", "it never applies to this type: {cs_str(m.group(5) or "")}")]')
                elif rest.startswith("NOT IMPLEMENTED"):
                    out.append(f'[UncheckedSpecificationRule("{name}", "{text}", "not implemented: {cs_str(rest)}")]')
        i += 1
    return out


def header(what="from the ISO 20022 specification"):
    """the first lines of a generated file"""
    if PACKAGE:
        return [COPYRIGHT, f"// Generated by tools/generator/generate_validators.py {what}. Do not edit: regenerate (tools/generator/README.md)."]
    return [f"// Generated by tools/generator/generate_validators.py {what} (prototype). Do not edit: regenerate."]


def namespace_of(kind, area=None):
    """the namespace of a generated validator: the package's, or Gen for the prototype's flat folder"""
    if not PACKAGE:
        return "Gen" if area is None else f"Gen.{area}"
    return {"component": f"{PKG_NS}.Components", "choice": f"{PKG_NS}.ChoiceValidators", "codeset": f"{PKG_NS}.CodesetValidators"}.get(kind, f"{PKG_NS}.{area}")


def xml_text(t):
    return (t or "").replace("&", "&amp;").replace("<", "&lt;").replace(">", "&gt;")


def remarks(e):
    """the specification's own words for the type, as the remarks of its validator (package files only)"""
    if not PACKAGE:
        return []
    out = ["/// <remarks>", f"/// ISO ID: {e.get('id', '')}."]
    if e.get("definition"):
        out += ["///"] + [f"/// {xml_text(l)}".rstrip() for l in e["definition"].splitlines() if l.strip()]
    return out + ["/// </remarks>"]


def code_validator_new(m, t):
    """`new XValidator()`: the hand-written one of the code set if there is one, else the generated one"""
    if t in m.hand and m.hand[t][1] == "Codesets":
        return f"new BeneficialStrategies.Iso20022.Messages.Validation.CodesetValidators.{m.hand[t][0]}()"
    return f"new {t}Validator()"


def emit_code_validator(t):
    return (
        "\n".join(header("")) + f"\n\nnamespace {namespace_of('codeset')};\n\n"
        f"/// <summary>Checks a <see cref=\"BeneficialStrategies.Iso20022.Codesets.{t}\"/> against the registry of its code set.</summary>\n"
        f"public class {t}Validator : BeneficialStrategies.Iso20022.Messages.Validation.ExternalCodesetAbstractValidator<BeneficialStrategies.Iso20022.Codesets.{t}>\n{{\n"
        f"    /// <summary>Checks against the given registry of the code set.</summary>\n"
        f"    /// <param name=\"registry\">The registry of the code set.</param>\n"
        f"    public {t}Validator(BeneficialStrategies.Iso20022.Messages.Validation.IExternalCodeRegistry<BeneficialStrategies.Iso20022.Codesets.{t}> registry)\n        : base(registry) {{ }}\n\n"
        f"    /// <summary>Checks against the registry of the code set that the package provides.</summary>\n"
        f"    public {t}Validator() {{ }}\n}}\n"
    )


def rule_tuple(r):
    """a rule R of the IR (rules_ir.py) as the tuple the emitter reads: (kind, mustBe, onCondition, collection, itemCondition)"""
    return (r.get("kind", "ComplexRule" if (r.get("when") or r.get("eachWhen")) else "SimpleRule"), section_of(r["must"]),
            section_of(r["when"]) if r.get("when") else None, r.get("each"), section_of(r["eachWhen"]) if r.get("eachWhen") else None)


def translation_of(t):
    """the translation of the IR with its rules as tuples (None when there is none)"""
    if t is None:
        return None
    t = dict(t)
    t["lenient_codes"] = bool(t.get("lenient_codes"))
    t["lenient_variants"] = bool(t.get("lenient_variants"))
    t["vacuous"] = bool(t.get("vacuous_without_condition_element"))
    t["rules"] = [rule_tuple(r) for r in t.get("rules", [])]
    # the same rule where the element is somewhere else in another version of the type: tried in order when the first does not fit
    t["alternatives"] = [[rule_tuple(r) for r in a["rules"]] for a in t.get("alternatives", [])]
    return t


def load_translation(name, prose):
    return translation_of(ri.load_translation(name, prose))


def section_of(spec):
    """{"connector": "AND", "rules": [["Presence", "/A"], ["EqualToValue", "/B", "x"]]} -> (connector, [(type, left, right)])"""
    return (spec.get("connector", "AND"), [(r[0], r[1], r[2] if len(r) > 2 else None) for r in spec["rules"]])


def hand_rules_file(name):
    """the hand-written rules of a type (`<Type>Validator.Rules.cs`, next to the validator), or None"""
    for d in RULES_DIRS:
        for f in glob.glob(os.path.join(d, "**", f"{name}Validator.Rules.cs"), recursive=True):
            return f
    return None


def emit_type(g, e, report):
    m = g.m
    name = e["name"]
    g.uid = 0  # the names of the loop variables start again in each type, so a change elsewhere does not touch this file
    itype = "I" + name
    props = m.ifaces.get(itype)
    if props is None:
        report["no_interface"].append(name)
        return None
    # a few messages of the same name are in two business areas (PaymentStatusReportV02 is in pacs and in pain): the interface is
    # named with its area, and the validator is in the namespace of the area
    area = next((c["name"].split(".")[0] for c in e.get("children", []) if c.get("xmlElementName") == "messageDefinitionIdentifier"), None)
    ns, itype_cs = namespace_of("component"), itype
    if area and PACKAGE:
        ns = namespace_of("message", area)
    if area and len(glob.glob(MSGS + f"MessageDefinitions/*/{itype}.cs")) > 1:
        itype_cs = f"BeneficialStrategies.Iso20022.{area}.{itype}"
        ns = namespace_of("message", area)
        # the members are those of the interface of this area (load_interfaces keeps one of the two under the bare name)
        own = MSGS + f"MessageDefinitions/{area}/{itype}.cs"
        if os.path.exists(own):
            with open(own, encoding="utf-8") as fh:
                props = m.ifaces[itype] = parse_props(fh.read())
    # children of kind messageElement / messageBuildingBlock
    elems = [c for c in e.get("children", []) if c.get("xmlElementName") in ("messageElement", "messageBuildingBlock")]
    consts = ri.type_rules(e)
    child_vals = OrderedDict()  # interface -> param name
    code_vals = OrderedDict()  # external code type -> param name
    lines = []
    mism = report["mismatch"]

    def pname(t):
        return t[1:][0].lower() + t[2:] + "Validator"

    for c in elems:
        mem = c["name"]
        for esc in ("_", "Value"):
            if mem not in props and mem + esc in props:
                mem += esc  # the model renames a member that has the name of its own type: SignatureChoice_, KeyExchangeInitiationValue
        if mem not in props and mem == name and "Value" in props:
            mem = "Value"  # a one-member component whose member has the name of the component: QueryReference.QueryReference, PriceSource.PriceSource
        if mem not in props:
            mism.append(f"{name}.{mem}: in the spec, not on the interface")
            continue
        t, nullable, coll = props[mem]
        mn = int(c.get("minOccurs", "1"))
        mxs = c.get("maxOccurs")
        mx = int(mxs) if mxs and mxs.isdigit() else None
        # unbounded collections have no maxOccurs attribute in the census; single ones have "1"
        is_coll_spec = mxs is None or (mx is not None and mx > 1)
        if is_coll_spec != coll:
            mism.append(f"{name}.{mem}: spec collection={is_coll_spec} (max {mxs}), interface collection={coll}")
        if not coll and (mn == 0) != nullable:
            mism.append(f"{name}.{mem}: spec min {mn}, interface nullable={nullable} collection={coll}")
        k = m.kind(t)
        w = f'"{name}.{mem}'
        if coll:
            if mn == 1:
                lines.append(f'RuleFor(x => x.{mem}).NotEmpty().WithMessage({w} must have at least {mn} item(s) ({mn}..{mxs or "n"})."); ')
            elif mn > 1:
                lines.append(f'RuleFor(x => x.{mem}).MinimumItems({mn}).WithMessage({w} must have at least {mn} item(s) ({mn}..{mxs or "n"})."); ')
            if mx is not None and mx > 1:
                lines.append(f'RuleFor(x => x.{mem}).MaximumItems({mx}).WithMessage({w} may have at most {mx} items."); ')
        else:
            if mn >= 1:
                if k in ("iface", "class", "choice"):
                    lines.append(f'RuleFor(x => x.{mem}).NotNull().WithMessage({w} is required (1..1)."); ')
                elif k in ("struct", "extcode", "enum"):
                    lines.append(f'RuleFor(x => x.{mem}).NotDefaultValue().WithMessage({w} is required (1..1)."); ')
        if k == "class" and t.endswith("Amount") and not coll:
            lines.append(f'When(x => x.{mem} is not null, () => RuleFor(x => (string)x.{mem}!.Currency).NotEmpty().WithMessage({w}.Currency is required.")); ')
        if k in ("iface", "choice"):
            if t not in child_vals:
                child_vals[t] = pname(t)
            if coll:
                lines.append(f"RuleForEach(x => x.{mem}).SetValidator({child_vals[t]}!);")
            else:
                lines.append(f"RuleFor(x => x.{mem}).SetValidator({child_vals[t]}!);")
        elif k == "extcode":
            # the value is checked against the registry of its code set (live, when the consumer asks for it)
            g.ext_used.add(t)
            code_vals.setdefault(t, t[0].lower() + t[1:] + "Validator")
            v = code_vals[t]
            if coll:
                lines.append(f"RuleForEach(x => x.{mem}).SetValidator({v}!);")
            elif nullable:
                lines.append(f"When(x => x.{mem} is not null, () => RuleFor(x => x.{mem}!.Value).SetValidator({v}!));")
            else:
                lines.append(f"RuleFor(x => x.{mem}).SetValidator({v}!);")

    # constraints
    rule_lines = []
    hand_file = hand_rules_file(name)
    hand_text = ""
    if hand_file:
        with open(hand_file, encoding="utf-8") as fh:
            hand_text = fh.read()
    needs_hand = False  # a rule that is not generated: it is written by hand, in <Type>Validator.Rules.cs

    def by_hand(cname, why, prose):
        """the comment of a rule that is not generated: written by hand (and found there), or not implemented yet"""
        nonlocal needs_hand
        needs_hand = True
        if f'WithName("{cname}")' in hand_text:
            note_kind(cname, "coexistence" if "Iso15022CoexistenceEnabled" in hand_text else "rule")  # a rule written by hand reads its own member too
            report.setdefault("hand_rules", []).append(f"{name}.{cname}")
            rule_lines.append(f"// {cname}: implemented by hand in {name}Validator.Rules.cs ({why}).")
        else:
            report["pending"].append(f"{name}.{cname}")
            rule_lines.append(f"// {cname}: NOT IMPLEMENTED, to be written by hand in {name}Validator.Rules.cs ({why}).")
        rule_lines.append(f"//   {prose}")
        rule_lines.append("")

    def build(rules):
        """the C# expression of one or more rules, all of which must hold. A rule is (kind, mustBe, onCondition) or, when it is
        about each item of a collection, (kind, mustBe, onCondition, collection, itemCondition): the collection is walked once and
        the condition and the consequence of the item are both read on the same item."""
        parts = []
        g.uid = 0  # the names of the loop variables start again in each rule: a rule reads the same wherever it is
        for r in rules:
            kind, must, cond = r[:3]
            each, each_cond = (r[3], r[4]) if len(r) > 3 else (None, None)
            if g.vacuous_ok and cond is not None:
                try:
                    g.section("x", itype, cond, cond=True)
                except Unsupported as u:
                    if "has no member" in str(u):
                        continue  # "if X is present then ...", and the type has no X: the rule never applies
                    raise
            if each:
                (name_, idx_), = segs(each)
                ct, _, is_coll = g.member("x", itype, name_)
                v = g.var()
                inner = g.section(v, ct, must)
                if each_cond is not None:
                    inner = f"!({g.section(v, ct, each_cond, cond=True)}) || ({inner})"
                body = f"(x?.{name_} ?? []).All({v} => {inner})"
                parts.append(body if cond is None else f"!({g.section('x', itype, cond, cond=True)}) || ({body})")
                continue
            body_must = g.section("x", itype, must)
            parts.append(body_must if (kind == "SimpleRule" or cond is None) else f"!({g.section('x', itype, cond, cond=True)}) || ({body_must})")
        if not parts:
            return None
        return parts[0] if len(parts) == 1 else " && ".join(f"({p})" for p in parts)

    def reading(rules):
        out = []
        for r in rules:
            kind, must, cond = r[:3]
            each, each_cond = (r[3], r[4]) if len(r) > 3 else (None, None)
            pre = ("if " + g.english(cond) + ": " if cond is not None else "")
            if each:
                pre += f"in each {each.strip('/')}" + (": if " + g.english(each_cond) + ": " if each_cond is not None else ": ")
                out.append(f"{pre}{g.english(must)}")
            else:
                out.append(f"{pre if kind != 'SimpleRule' else ''}{g.english(must)}")
        return "; and ".join(out)

    def expected_of(typ, l, r_):
        """what a test expects of its field, in words that name no value of the message"""
        if typ == "Presence":
            return "must be present"
        if typ == "Absence":
            return "must not be present"
        m_agg = re.match(r"^(sum of|number (?:of )?occurrences (?:of )?) ?(/?[\w/\[\]\*@]+)$", r_ or "", re.I)
        if typ in ("EqualToValue", "DifferentFromValue") and m_agg:
            what = "the sum of " if m_agg.group(1).lower().startswith("sum") else "the number of occurrences of "
            return ("must equal " if typ == "EqualToValue" else "must not equal ") + what + property_of(m_agg.group(2))
        if typ == "EqualToValue" and not re.match(r"^(sum of|number)", r_ or "", re.I):
            return f'must equal {r_}'
        if typ == "DifferentFromValue" and not re.match(r"^(sum of|number)", r_ or "", re.I):
            return f'must not equal {r_}'
        if typ == "EqualToNode":
            return f"must equal {property_of(r_)}"
        if typ == "DifferentFromNode":
            return f"must differ from {property_of(r_)}"
        if typ in ("WithInList", "NotWithInList"):
            return ("must be one of " if typ == "WithInList" else "must not be one of ") + r_
        return g.english(("AND", [(typ, l, r_)]))

    ROWWISE = ("Presence", "Absence", "EqualToValue", "DifferentFromValue", "WithInList", "NotWithInList", "EqualToNode", "DifferentFromNode")

    def row_loops(body, counter, v, vt, t, l, r_, what, prefix, pad):
        """Writes (to body) one loop for each collection of the path, so that a failing test is named by its rows: Underlying[0].TransactionInformation[2].Case.
        Returns False, writing nothing, when the path is not a chain of single elements and collections marked [*] with something after the last [*]."""
        ss = segs(l)
        last = max(i for i, (_n, ix) in enumerate(ss) if ix == "*")
        if last + 1 >= len(ss):
            return False
        cur, ctype = v, vt
        for n_, ix in ss:
            if n_.startswith("@"):
                continue  # the Currency of an amount, last
            ct, _, coll = g.member(cur, ctype, n_)
            if (ix == "*") != bool(coll):
                return False
            cur, ctype = g.access(cur, ctype, n_, ct), ct
        rest_path = "/" + "/".join(n_ + ("" if ix is None else "[*]" if ix == "*" else f"[{ix}]") for n_, ix in ss[last + 1:])
        counter[0] += 1
        found = f"found{counter[0]}"
        start = len(body)
        if t == "Presence":
            body.append(f"{pad}var {found} = 0;")  # the rows are counted to tell "no row has it" from "there is no row"
        cur, ctype, indent, rvs, parts, lit = v, vt, pad, [], [], ""
        for n_, ix in ss[:last + 1]:
            ct, _, _c = g.member(cur, ctype, n_)
            acc = g.access(cur, ctype, n_, ct)
            if ix == "*":
                counter[0] += 1
                rv, item = f"r{counter[0]}", g.var()
                body.append(f"{indent}var {rv} = 0;")
                body.append(f"{indent}foreach (var {item} in {acc} ?? [])")
                body.append(f"{indent}{{")
                indent += "    "
                parts += [f'"{lit}{n_}["', rv]
                lit = "]."
                rvs.append(rv)
                cur, ctype = item, ct
            else:
                lit += n_ + "."
                cur, ctype = acc, ct
        test = g.boolean(cur, ctype, t, rest_path, r_, rx=v, ritype=vt)
        label = " + ".join(parts) + f' + "{lit}{property_of(rest_path)}"'
        if test.strip() == "true":
            del body[start:]  # the test always holds (it is about a code that this version of the type does not have): nothing to say, no loop to write
            return True
        if t == "Presence":
            body.append(f"{indent}{found}++;")
        body.append(f"{indent}if (!({test}))")
        body.append(f'{indent}    Fail({prefix}{label}, "{cs_str(what)}");')
        for rv in reversed(rvs):
            indent = indent[:-4]
            body.append(f"{indent}    {rv}++;")
            body.append(f"{indent}}}")
        if t == "Presence":
            body.append(f"{pad}if ({found} == 0)")
            body.append(f'{pad}    Fail({prefix}"{property_of("/" + "/".join(n_ for n_, _ix in ss[:last + 1]))}", "must have at least one occurrence with {cs_str(property_of(rest_path))}");')
        return True

    def named_rule(rules, cname, prose):
        """The rule as C# that names the field of each test that fails (as FluentValidation names a property; a row of a collection by its index), or
        None when a part of it is not one this can name (the rule is then the plain Must). The tests of the consequence are made one at a time: a failing
        one is a failure with its property and what it expects. A test about each item of a collection names the failing rows. The text never carries
        a value of the message."""
        g.uid = 0
        body = []
        counter = [0]

        def tests(v, vt, sec, prefix, indent, because=""):
            conn, brs = sec
            pad = " " * indent
            if conn == "OR" and len(brs) > 1:
                test = g.section(v, vt, sec)
                body.append(f"{pad}if (!({test}))")
                body.append(f'{pad}    Fail({prefix}"{property_of(brs[0][1])}", "one of these must hold: {cs_str(g.english(sec))}{cs_str(because)}");')
                return
            for br in brs:
                t, l, r_ = br
                path = re.sub(r"^substring\((.+?),\s*\d+,\s*\d+\)$", r"\1", l)
                what = expected_of(t, l, r_) + because  # what the field must satisfy, and when (the condition of the rule), so the caller knows what to fix
                if t in ROWWISE and "[*]" in path and path == l and "[*]" not in (r_ or "") and row_loops(body, counter, v, vt, t, l, r_, what, prefix, pad):
                    continue
                if t == "SameInAll":
                    # the rows whose value is not the first one's (the other path, when there is one, is the first): each is a failure that names its row
                    try:
                        rows = []
                        if r_:
                            rr = g.rows_of(v, vt, r_, True)
                            if rr is None:
                                sv = g.values_of(v, vt, r_)
                                rows.append(f'new (string, object?, int)[] {{ ("{property_of(r_)}", {sv}.FirstOrDefault(), -1) }}')
                            elif rr != []:
                                rows.append(rr)
                        lr = g.rows_of(v, vt, l, True)
                        if lr is None or lr == []:
                            raise Unsupported("rows")
                        rows.append(lr)
                    except Unsupported:
                        rows = None
                    if rows:
                        collection = l.strip("/").split("[")[0].split("/")[0]
                        body.append(f'{pad}foreach (var different in RuleOps.Differing({".Concat(".join(rows[:1] + [q + ")" for q in rows[1:]])}, rule.OccurrenceKey, "{cname}", "{collection}"))')
                        note_kind(cname, "occurrence")
                        body.append(f'{pad}    Fail({prefix}different.Property, "must be the same as " + ctx.Path({prefix}different.First));')
                        continue
                prop = property_of(path)
                test = g.section(v, vt, ("AND", [br]))
                if test.strip() == "true":
                    continue  # the test always holds in this type
                body.append(f"{pad}if (!({test}))")
                body.append(f'{pad}    Fail({prefix}"{prop}", "{cs_str(what)}");')

        for k, r in enumerate(rules):
            kind, must, cond = r[:3]
            each, each_cond = (r[3], r[4]) if len(r) > 3 else (None, None)
            if g.vacuous_ok and cond is not None:
                try:
                    g.section("x", itype, cond, cond=True)
                except Unsupported as u:
                    if "has no member" in str(u):
                        continue
                    raise
            conditions = []
            if cond is not None and kind != "SimpleRule":
                conditions.append(g.english(cond))
            if each_cond is not None:
                conditions.append(g.english(each_cond))
            because = (" when " + " and ".join(f"({c})" if " or " in c else c for c in conditions)) if conditions else ""
            because = re.sub(r"\[(\d+)\]", lambda m_: f"[{int(m_.group(1)) - 1}]", because)  # the specification counts from 1; a property is named from 0, as the field it names is
            depth = 2
            if cond is not None and kind != "SimpleRule":
                cond_cs = g.section('x', itype, cond, cond=True)
                if cond_cs.strip() == "false":
                    continue  # the condition is never met in this type (an element it names is not there): the rule never applies
                body.append(f"    if ({cond_cs})")
                body.append("    {")
                depth = 2
            else:
                depth = 1
            if each:
                (name_, idx_), = segs(each)
                ct, _, is_coll = g.member("x", itype, name_)
                if not is_coll:
                    raise Unsupported(f"{name_} is not a collection of this type")
                v = g.var()
                row = f"row{k}"
                pad = " " * (depth * 4)
                body.append(f"{pad}var {row} = 0;")
                body.append(f"{pad}foreach (var {v} in x?.{name_} ?? [])")
                body.append(f"{pad}{{")
                body.append(f'{pad}    var {row}Name = "{name_}[" + {row}++ + "].";')
                if each_cond is not None:
                    body.append(f"{pad}    if ({g.section(v, ct, each_cond, cond=True)})")
                    body.append(f"{pad}    {{")
                    tests(v, ct, must, f"{row}Name + ", depth * 4 + 8, because)
                    body.append(f"{pad}    }}")
                else:
                    tests(v, ct, must, f"{row}Name + ", depth * 4 + 4, because)
                body.append(f"{pad}}}")
            else:
                tests("x", itype, must, "", depth * 4, because)
            if cond is not None and kind != "SimpleRule":
                body.append("    }")
        if not body:
            return None
        out = ["RuleFor(x => x).Custom((x, ctx) =>", "{", "    void Fail(string property, string expected) =>",
               f'        ctx.Report("{cname}", "{name}: {cs_str(prose)} ({cname}).", property, expected);']
        return out + body + ["});"]

    for c in consts:
        g.lenient_codes = g.lenient_variants = g.vacuous_ok = False  # the flags of a reading hold for that rule only
        cname = rule_identifier(c["name"])  # the name of a rule is an identifier: the ErrorCode, and the member of the state of the validation
        prose = c["text"]
        tr = translation_of(c["translation"])
        ex = c["expression"]
        source, rules, why = "the specification's expression", None, None
        if ex:
            if "error" in ex:
                why = ex["error"]
                report["unsupported"].append(f"{name}.{cname}: {why}")
            else:
                try:
                    rules = [rule_tuple(ex["rule"])]
                    build(rules)
                except Unsupported as u:
                    rules, why = None, str(u)
                    report["unsupported"].append(f"{name}.{cname}: {why}")
        else:
            if c["guideline"]:
                report["guidelines"].append(f"{name}.{cname}")
                rule_lines.append(f"// {cname}: a guideline of the specification, delegated to the caller:")
                rule_lines.append(f"//   {prose}")
                rule_lines.append(f'RuleFor(x => x).Custom((x, ctx) => ctx.Guide(x, "{cname}", "{name}", "{cs_str(prose)}"));')
                rule_lines.append("")
                note_kind(cname, "guideline")
                continue
            report["prose_only"].append(f"{name}.{cname}")
            why = "the specification gives the rule in prose only"
        if rules is None and tr is not None and tr.get("check"):
            # a reading that names a check written in C# (CoexistenceChecks), for a rule that is the same on many types and walks the object: the
            # translation says which check, what it leaves out ("except") and which state of the validation turns it on ("state"), as a rule written by hand reads it
            state = tr.get("state")
            # the arguments of the check after the object: numbers and names, written as they are (a number) or quoted (a name); "except" is a list of names
            given = tr.get("args", []) + tr.get("except", [])
            names = [a for a in given if isinstance(a, str)]
            if PACKAGE and len(names) > 6:
                # a long list is written once (Support/CheckNames.<rule>) and the rule refers to it, so that 383 rules do not repeat it
                key = f"{cname}_{tr['file'].split('.')[1]}"
                g.check_names[key] = names
                args = "".join(f", {a}" for a in given if isinstance(a, int)) + f", CheckNames.{key}"
            else:
                args = "".join(f", {a}" if isinstance(a, int) else f', "{a}"' for a in given)
            report["translated_rules"].append(f"{name}.{cname}")
            rule_lines.append(f"// ── {cname} ── {tr.get('reading') or tr['check']}")
            rule_lines.append(f"// {prose}")
            check_cs = tr["check"] if "." in tr["check"] else "CoexistenceChecks." + tr["check"]  # a check of another class is written with it
            rule_lines.append(f"// (the rule is read from the prose (translations/{tr['file']}), and checked by {check_cs}, which names each field it refuses)")
            rule_lines.append("RuleFor(x => x).Custom((x, ctx) =>")
            rule_lines.append("{")
            note_kind(cname, "coexistence" if state == "Iso15022CoexistenceEnabled" else "misplaced" if tr.get("context") and "MisplacedValueChecks" in tr["check"] else "agreement" if "AgreementChecks" in tr["check"] else "supplementary" if "SupplementaryDataChecks" in tr["check"] else "rule")
            if state:
                rule_lines.append(f"    if (!rule.{state}) return;")
            # "context": the check reads the state of the validation (it is given ctx.Iso()); "related": a finding names a property its detail ends with; "severity": Warning for a heuristic
            ctx_arg = (", rule" if tr.get("context") else "") + (f', "{cname}"' if tr.get("rule_name") else "")
            detail = "finding.Detail + (finding.Related is null ? string.Empty : ctx.Path(finding.Related))" if tr.get("related") else "finding.Detail"
            sev = ""  # the severity is the setting of the rule (a heuristic is a warning by default, as the settings of its kind say)
            rule_lines.append(f"    foreach (var finding in {check_cs}(x{ctx_arg}{args}))")
            rule_lines.append(f'        ctx.Report("{cname}", "{name}: {cs_str(prose)} ({cname}).", finding.Property, {detail}{sev});')
            rule_lines.append("});")
            rule_lines.append("")
            continue
        if rules is None and tr is not None and tr.get("rules"):
            # written once from the prose, reviewed, and kept in translations/ (see the README)
            first_error = None
            g.lenient_codes = tr["lenient_codes"]
            g.lenient_variants = tr["lenient_variants"]
            g.vacuous_ok = tr["vacuous"]
            for candidate in [tr["rules"]] + tr["alternatives"]:
                try:
                    build(candidate)
                    rules, source = candidate, f"read from the prose (translations/{tr['file']})"
                    break
                except Unsupported as u:
                    first_error = first_error or u
            if rules is None:
                g.lenient_codes = g.lenient_variants = g.vacuous_ok = False
                report["unsupported"].append(f"{name}.{cname}: translation {tr['file']}: {first_error}")
                why = f"translation {tr['file']} does not fit this type: {first_error}"
        if rules is None and tr is not None and tr.get("known_issue"):
            # a rule that cannot be checked on the message (it is about meaning, or about another message): not an error, not pending;
            # kept in docs/KnownRuleChallenges.md
            report["known_issues"].append(f"{name}.{cname}")
            report.setdefault("known_issue_details", {})[f"{name}.{cname}"] = {"why": tr["known_issue"], "text": prose}
            rule_lines.append(f"// {cname}: delegated to the caller (docs/KnownRuleChallenges.md), not decided by the message: {tr['known_issue']}")
            rule_lines.append(f"//   {prose}")
            rule_lines.append(f'RuleFor(x => x).Custom((x, ctx) => ctx.Judge(x, "{cname}", "{name}", "{cs_str(prose)}"));')
            rule_lines.append("")
            note_kind(cname, "delegated")
            continue
        if rules is None and tr is not None and tr.get("hand"):
            why = tr["hand"]  # a rule that is to be written in C#, and why it cannot be a reading
        if rules is None:
            by_hand(cname, why, prose)
            continue
        expr = build(rules)
        g.lenient_codes = g.lenient_variants = g.vacuous_ok = False
        if expr is None:
            report["known_issues"].append(f"{name}.{cname}")
            report.setdefault("known_issue_details", {})[f"{name}.{cname}"] = {
                "why": "it never applies to this type: its condition is about an element the type does not have", "text": prose}
            rule_lines.append(f"// {cname}: never applies to this type: its condition is about an element the type does not have (docs/KnownRuleChallenges.md).")
            rule_lines.append(f"//   {prose}")
            rule_lines.append("")
            continue
        report["generated_rules" if source.startswith("the spec") else "translated_rules"].append(f"{name}.{cname}")
        if tr is not None and not source.startswith("the spec"):
            # naming the fields reads the rule again, as the reading says to read it
            g.lenient_codes, g.lenient_variants, g.vacuous_ok = tr["lenient_codes"], tr["lenient_variants"], tr["vacuous"]
        rows = many = None
        if len(rules) == 1 and rules[0][2] is None and not (len(rules[0]) > 3 and rules[0][3]) and len(rules[0][1][1]) == 1 and rules[0][1][1][0][0] == "AtMostOne":
            # "at most one occurrence": each occurrence after the first is a failure that names its row and the first one
            _t, left, right = rules[0][1][1][0]
            try:
                parts = [g.rows_of("x", itype, q.partition("=")[0], True, q.partition("=")[2] or None) for q in [left] + (right.split(",") if right else [])]
                parts = [q for q in parts if q != []]
                if not parts:
                    raise Unsupported("none of the alternatives is in the type")
            except Unsupported:
                parts = [None]
            many = ".Concat(".join(parts[:1] + [q + ")" for q in parts[1:]]) if None not in parts else None
        if many:
            rule_lines.append(f"// ── {cname} ── {reading(rules)}")
            rule_lines.append(f"// {prose}")
            rule_lines.append(f"// (the rule is {source}; each occurrence after the first names its row and the first one)")
            rule_lines.append("RuleFor(x => x).Custom((x, ctx) =>")
            rule_lines.append("{")
            collection = left.strip("/").split("[")[0].split("/")[0]
            rule_lines.append(f'    foreach (var extra in RuleOps.Surplus({many}, rule.OccurrenceKey, "{cname}", "{collection}"))')
            note_kind(cname, "occurrence")
            rule_lines.append(f'        ctx.Report("{cname}", "{name}: {cs_str(prose)} ({cname}).", extra.Property, "more than one occurrence; the first is " + ctx.Path(extra.First));')
            rule_lines.append("});")
            rule_lines.append("")
            continue
        if len(rules) == 1 and rules[0][2] is None and not (len(rules[0]) > 3 and rules[0][3]) and len(rules[0][1][1]) == 1 and rules[0][1][1][0][0] == "SumAtMost":
            # a sum over a collection: one failure for the collection (it is the rows together that are too much), naming the collection and the limit
            _t, left, right = rules[0][1][1][0]
            sum_rows = g.rows_of("x", itype, left, True)
            if sum_rows:
                coll = left.strip("/").split("[")[0]
                member = left.strip("/").split("/")[-1]
                rule_lines.append(f"// ── {cname} ── {reading(rules)}")
                rule_lines.append(f"// {prose}")
                rule_lines.append(f"// (the rule is {source}; the failure names the collection)")
                rule_lines.append("RuleFor(x => x).Custom((x, ctx) =>")
                rule_lines.append("{")
                rule_lines.append(f"    foreach (var sum in RuleOps.SumOver({sum_rows}, {int(right)}))")
                rule_lines.append(f'        ctx.Report("{cname}", "{name}: {cs_str(prose)} ({cname}).", "{coll}", "the sum of {member} over its " + sum.Rows + " occurrences is " + sum.Total.ToString(System.Globalization.CultureInfo.InvariantCulture) + ", more than {int(right)}");')
                rule_lines.append("});")
                rule_lines.append("")
                continue
        if len(rules) == 1 and rules[0][2] is None and not (len(rules[0]) > 3 and rules[0][3]) and len(rules[0][1][1]) == 1 and rules[0][1][1][0][0] == "AllDifferent":
            # "all different" over the occurrences of one collection: each repeat is a failure that names its row and the row it repeats
            _t, left, right = rules[0][1][1][0]
            try:
                parts = [g.rows_of("x", itype, p) for p in (left, right) if p]
                rows = ".Concat(".join(parts[:1] + [q + ")" for q in parts[1:]]) if parts and None not in parts else None
            except Unsupported:
                rows = None
        if rows:
            rule_lines.append(f"// ── {cname} ── {reading(rules)}")
            rule_lines.append(f"// {prose}")
            rule_lines.append(f"// (the rule is {source}; each repeat names its row and the row it repeats)")
            rule_lines.append("RuleFor(x => x).Custom((x, ctx) =>")
            rule_lines.append("{")
            collection = left.strip("/").split("[")[0].split("/")[0]
            rule_lines.append(f'    foreach (var repeat in RuleOps.Repeated({rows}, rule.OccurrenceKey, "{cname}", "{collection}"))')
            note_kind(cname, "occurrence")
            rule_lines.append(f'        ctx.Report("{cname}", "{name}: {cs_str(prose)} ({cname}).", repeat.Property, "the same value as " + ctx.Path(repeat.Of) + (repeat.Code is null ? string.Empty : " (" + repeat.Code + ")"));')
            rule_lines.append("});")
            rule_lines.append("")
            continue
        rule_lines.append(f"// ── {cname} ── {reading(rules)}")
        rule_lines.append(f"// {prose}")
        if not source.startswith("the spec"):
            rule_lines.append(f"// (the rule is {source})")
        try:
            named = named_rule(rules, cname, prose) if NAME_FIELDS else None
        except Unsupported:
            named = None
        if named:
            rule_lines.extend(named)
            rule_lines.append("")
            continue
        note_kind(cname, "rule")
        rule_lines.append("RuleFor(x => x)")
        rule_lines.append(f"    .Must(x => {expr})")
        rule_lines.append(f'    .WithName("{cname}")')
        rule_lines.append(f'    .WithErrorCode("{cname}")')
        rule_lines.append(f'    .WithMessage("{name}: {cs_str(prose)} ({cname}).");')
        rule_lines.append("")

    rule_lines = inject_rule_settings(rule_lines)

    # class
    cls = f"{name}Validator"
    all_vals = list(child_vals.items()) + list(code_vals.items())
    params = ",\n        ".join(f"IValidator<{t}> {p}" for t, p in all_vals)
    def default_for(t):
        if t in code_vals:
            return code_validator_new(m, t)
        return f"new {t[1:]}{'_' if m.kind(t) == 'choice' else ''}Validator()"

    out = []
    out.extend(header())
    out.append("")
    out.append(f"namespace {ns};")
    out.append("")
    out.append(f"/// <summary>Validates <see cref=\"{itype_cs}\"/> per the ISO 20022 specification.</summary>")
    out.extend(remarks(e))
    out.extend(spec_rule_attributes(rule_lines))
    # in the package every validator of a type is partial with the hook, so a rule written by hand can be added later (in
    # <Type>Validator.Rules.cs) without changing the generated file; the prototype has it only where a rule needs it
    hook = needs_hand or PACKAGE
    out.append(f"public {'partial ' if hook else ''}class {cls} : AbstractValidator<{itype_cs}>")
    out.append("{")
    if all_vals:
        out.append("    /// <summary>Validates with the given validators of its members.</summary>")
        out.append(f"    public {cls}(\n        {params}\n    )")
    else:
        out.append("    /// <summary>Validates the type.</summary>")
        out.append(f"    public {cls}()")
    out.append("    {")
    for l in lines + ([""] if lines and rule_lines else []) + rule_lines:
        out.append(("        " + l) if l else "")
    if hook:
        out.append("        AddHandWrittenRules();")
    out.append("    }")
    if hook:
        out.append("")
        out.append("    /// <summary>The rules of the specification that are written by hand, in <c>" + cls + ".Rules.cs</c>.</summary>")
        out.append("    partial void AddHandWrittenRules();")
    if area and PACKAGE:
        # the validator of a message gives the application its say first: the state of the validation is updated for this message (IsoValidationContext.UpdateContextForMessage)
        out.append("")
        out.append("    /// <inheritdoc/>")
        out.append(f"    protected override bool PreValidate(ValidationContext<{itype_cs}> context, FluentValidation.Results.ValidationResult result)")
        out.append("    {")
        out.append("        context.ApplyMessageContext();")
        out.append("        return base.PreValidate(context, result);")
        out.append("    }")
    if all_vals:
        out.append("")
        out.append("    /// <summary>Validates with the default validator of each member.</summary>")
        out.append(f"    public {cls}()\n        : this({', '.join(default_for(t) for t, _ in all_vals)}) {{ }}")
    out.append("}")
    return (cls if not area or ns == "Gen" else f"{area}.{cls}"), "\n".join(out) + "\n", list(child_vals)


def emit_choice(g, e, report):
    """A choice is validated variant by variant: the Value of each alternative (and any other member of it) by its own validator."""
    m = g.m
    name = e["name"]
    itype = "I" + name
    g.uid = 0
    folder = MSGS + f"Choices/{name}/"
    variants = sorted(glob.glob(folder + "I*.cs"))
    if not variants:
        report["mismatch"].append(f"{name}: a choice whose alternatives are not on the model")
    vals = OrderedDict()  # interface -> param
    code_vals = OrderedDict()
    blocks = []
    for f in variants:
        vname = os.path.basename(f)[:-3]  # IFinancialInstitutionIdentification
        with open(f, encoding="utf-8") as fh:
            props = parse_props(fh.read())
        var = f"{vname[1:][0].lower()}{vname[2:]}VariantValidator"
        full = f"BeneficialStrategies.Iso20022.Choices.{name}.{vname}"
        rules = []
        for mem, (t, nullable, coll) in props.items():
            k = m.kind(t)
            w = f'"{name}.{vname[1:]}.{mem}'
            if k in ("iface", "choice"):
                vals.setdefault(t, t[1:][0].lower() + t[2:] + "Validator")
                v = vals[t]
                if coll:
                    rules.append(f"{var}.RuleForEach(x => x.{mem}).SetValidator({v}!);")
                elif nullable:
                    rules.append(f"{var}.When(x => x.{mem} is not null, () => {var}.RuleFor(x => x.{mem}).SetValidator({v}!));")
                else:
                    rules.append(f'{var}.RuleFor(x => x.{mem}).NotNull().WithMessage({w} is required (1..1)."); ')
                    rules.append(f"{var}.RuleFor(x => x.{mem}).SetValidator({v}!);")
            elif k == "extcode":
                g.ext_used.add(t)
                code_vals.setdefault(t, t[0].lower() + t[1:] + "Validator")
                v = code_vals[t]
                if coll:
                    rules.append(f"{var}.RuleForEach(x => x.{mem}).SetValidator({v}!);")
                elif nullable:
                    rules.append(f"{var}.When(x => x.{mem} is not null, () => {var}.RuleFor(x => x.{mem}!.Value).SetValidator({v}!));")
                else:
                    rules.append(f'{var}.RuleFor(x => x.{mem}).NotDefaultValue().WithMessage({w} is required (1..1)."); ')
                    rules.append(f"{var}.RuleFor(x => x.{mem}).SetValidator({v}!);")
            elif not nullable and not coll:
                if k in ("struct", "enum"):
                    rules.append(f'{var}.RuleFor(x => x.{mem}).NotDefaultValue().WithMessage({w} is required (1..1)."); ')
                elif k == "class":
                    rules.append(f'{var}.RuleFor(x => x.{mem}).NotNull().WithMessage({w} is required (1..1)."); ')
        blocks.append((var, full, rules))
    all_vals = list(vals.items()) + list(code_vals.items())
    params = ",\n        ".join(f"IValidator<{t}> {p}" for t, p in all_vals)

    def default_for(t):
        if t in code_vals:
            return code_validator_new(m, t)
        return f"new {t[1:]}{'_' if m.kind(t) == 'choice' else ''}Validator()"

    cls = f"{name}_Validator"
    out = [*header(), "", f"namespace {namespace_of('choice')};", "", f"/// <summary>Validates each alternative of <see cref=\"{itype}\"/>.</summary>",
           *remarks(e), f"public class {cls} : AbstractValidator<{itype}>", "{"]
    if all_vals:
        out.append("    /// <summary>Validates with the given validators of its alternatives' members.</summary>")
        out.append(f"    public {cls}(\n        {params}\n    )")
    else:
        out.append("    /// <summary>Validates the alternatives.</summary>")
        out.append(f"    public {cls}()")
    out.append("    {")
    for var, full, rules in blocks:
        out.append(f"        var {var} = new InlineValidator<{full}>();")
        out.extend("        " + r for r in rules)
        out.append("")
    if blocks:
        out.append("        this.SetVariantValidators(v =>")
        out.append("        {")
        out.extend(f"            v.Add({var});" for var, _, _ in blocks)
        out.append("        });")
    out.append("    }")
    if all_vals:
        out.append("")
        out.append("    /// <summary>Validates with the default validator of each member.</summary>")
        out.append(f"    public {cls}()\n        : this({', '.join(default_for(t) for t, _ in all_vals)}) {{ }}")
    out.append("}")
    return cls, "\n".join(out) + "\n"


RULE_OPS = '''// Generated by tools/generator/generate_validators.py (prototype). The few helpers the generated rules read through.

namespace Gen;

internal static class RuleOps
{
    /// <summary>
    /// The path of a property of the object being validated, whole: a validator of a component runs below the property of its parent
    /// (<c>ChargesAccount</c>) and below the item of a collection (<c>Record[0]</c>), and FluentValidation does not add that to a failure that a rule adds itself.
    /// </summary>
    internal static string Path<T>(this ValidationContext<T> ctx, string property) => ctx.PropertyChain.BuildPropertyPath(property);

    /// <summary>A failure of a rule at a property: <paramref name="rule"/> (the text of the rule and its name), the whole path of the property, and what is wrong there. The rule is the error code.</summary>
    internal static void Report<T>(this ValidationContext<T> ctx, string code, string rule, string property, string detail)
    {
        var path = ctx.Path(property);
        var severity = ctx.Iso().SettingsOf(code)?.Severity == RuleSeverity.Warning ? FluentValidation.Severity.Warning : FluentValidation.Severity.Error;  // the setting of the rule of that name, if it has any
        ctx.AddFailure(new FluentValidation.Results.ValidationFailure(path, rule + " " + path + ": " + detail + ".") { ErrorCode = code, Severity = severity });
    }

    /// <summary>The value as a number: an amount (its Amount), numeric text, or a number.</summary>
    internal static decimal? Number(object? v) => v switch
    {
        null => null,
        decimal d => d,
        int i => i,
        _ when v.GetType().GetProperty("Amount") is { } p && p.GetValue(v) is decimal a => a,
        _ => decimal.TryParse(v.ToString(), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var n) ? n : null,
    };

    /// <summary>The value, as text, is the literal (case-insensitive: the specification writes booleans in lower case).</summary>
    internal static bool IsText(object? v, string literal) =>
        v is not null && string.Equals(v.ToString(), literal, StringComparison.OrdinalIgnoreCase);

    /// <summary>The value (a code) is one of the codes of another code set, by name.</summary>
    internal static IRuleBuilderOptions<T, TProperty> NotDefaultValue<T, TProperty>(this IRuleBuilder<T, TProperty> rb) where TProperty : struct =>
        rb.SetValidator(new NotDefaultValuePropertyValidator<T, TProperty>());

    /// <summary>The part of the text of the value that starts at position <c>start</c> (the first is 1) and is at most <c>length</c> long.</summary>
    internal static string? Substring(object? v, int start, int length)
    {
        var s = v?.ToString();
        return s is null || start > s.Length ? null : s.Substring(start - 1, Math.Min(length, s.Length - start + 1));
    }

    /// <summary>The values that are there are all one value (an absent value is not a different one).</summary>
    internal static bool AllSame(IEnumerable<object?> values) =>
        values.Where(v => v is not null).Select(v => v!.ToString()).Distinct().Count() <= 1;

    /// <summary>The values that are there are all different from each other (an absent value is not one, and is not a repeat of another absent one).</summary>
    internal static bool AllDifferent(IEnumerable<object?> values)
    {
        var seen = new HashSet<string?>(StringComparer.Ordinal);
        foreach (var v in values)
        {
            if (v is not null && !seen.Add(Key(v))) return false;
        }
        return true;
    }

    /// <summary>
    /// The rows whose value repeats that of an earlier row: where it is, the row it repeats, and the value when it is a code (a code is not private; any other value is not
    /// named). An absent value is not a repeat.
    /// </summary>
    internal static IEnumerable<(string Property, string Of, string? Code)> Repeated(IEnumerable<(string Property, object? Value)> rows, Func<OccurrenceCandidate, object?> occurrenceKey, string rule, string collection)
    {
        var first = new Dictionary<object, string>();
        foreach (var (property, value) in rows)
        {
            if (value is null) continue;
            var held = value.GetType().GetProperty("Value")?.GetValue(value) ?? value;
            var key = occurrenceKey(new OccurrenceCandidate(rule, collection, OccurrenceKind.Value, value)) ?? string.Empty;
            if (first.TryGetValue(key, out var of)) yield return (property, of, held is Enum ? held.ToString() : null);
            else first[key] = property;
        }
    }

    /// <summary>The text of the value starts with one of the prefixes (compared exactly).</summary>
    internal static bool StartsWithAny(object? v, params string[] prefixes) =>
        v is not null && prefixes.Any(p => v.ToString()!.StartsWith(p, StringComparison.Ordinal));

    /// <summary>The sum of the values of the rows, with how many rows had a value, when it is greater than the limit (nothing when it is not).</summary>
    /// <summary>
    /// Whether the total is the sum of the terms, each added (1) or subtracted (-1). An absent term counts as nothing. There is nothing to compare, so it holds, when the total or every term
    /// is absent, and when the amounts are not all in one currency (amounts of different currencies cannot be added).
    /// </summary>
    internal static bool IsSum(object? total, params (int Sign, object? Value)[] terms)
    {
        var present = terms.Where(t => t.Value is not null).ToList();
        if (Number(total) is not { } expected || present.Count == 0) return true;
        var currencies = present.Select(t => t.Value).Append(total).Select(v => v!.GetType().GetProperty("Currency")?.GetValue(v)?.ToString()).Where(c => c is not null).Distinct();
        return currencies.Count() > 1 || present.Sum(t => t.Sign * (Number(t.Value) ?? 0m)) == expected;
    }

    /// <summary>The sum of the values of the rows, with how many rows had a value, when it is greater than the limit (nothing when it is not).</summary>
    internal static IEnumerable<(decimal Total, int Rows)> SumOver(IEnumerable<(string Property, object? Value, int Row)> rows, decimal limit)
    {
        var numbers = rows.Select(r => Number(r.Value)).Where(n => n is not null).Select(n => n!.Value).ToList();
        var total = numbers.Sum();
        if (total > limit) yield return (total, numbers.Count);
    }

    /// <summary>The rows whose value is not the one of the first row that has one (the lowest <c>Row</c>; what is the same value is the key of the state): where each is, and where that first row is.</summary>
    internal static IEnumerable<(string Property, string First)> Differing(IEnumerable<(string Property, object? Value, int Row)> rows, Func<OccurrenceCandidate, object?> occurrenceKey, string rule, string collection)
    {
        string? first = null;
        object? firstKey = null;
        foreach (var (property, value, _) in rows.Where(r => r.Value is not null).OrderBy(r => r.Row))
        {
            var key = occurrenceKey(new OccurrenceCandidate(rule, collection, OccurrenceKind.Value, value!)) ?? string.Empty;
            if (first is null)
            {
                first = property;
                firstKey = key;
            }
            else if (!Equals(key, firstKey)) yield return (property, first);
        }
    }

    /// <summary>At most one of the rows has a value (an absent value is not an occurrence).</summary>
    internal static bool AtMostOne(IEnumerable<(string Property, object? Value, int Row)> rows) => rows.Count(r => r.Value is not null) <= 1;

    /// <summary>
    /// The occurrences after the first (in the order of the items) that are not the same occurrence as the first (the key of the state says what is the same; by default every item is
    /// its own): where each is, and where the first is.
    /// </summary>
    internal static IEnumerable<(string Property, string First)> Surplus(IEnumerable<(string Property, object? Value, int Row)> rows, Func<OccurrenceCandidate, object?> occurrenceKey, string rule, string collection)
    {
        string? first = null;
        object? firstKey = null;
        foreach (var (property, value, _) in rows.Where(r => r.Value is not null).OrderBy(r => r.Row))
        {
            var key = occurrenceKey(new OccurrenceCandidate(rule, collection, OccurrenceKind.Occurrence, value!));
            if (first is null)
            {
                first = property;
                firstKey = key;
            }
            else if (!Equals(key, firstKey))
            {
                yield return (property, first);
            }
        }
    }

    // A variant of a choice (the Code of a rate type) is compared by the value it holds, not by the object.
    internal static string? Key(object v) => (v.GetType().GetProperty("Value")?.GetValue(v) ?? v).ToString();

    /// <summary>
    /// Whether a financial institution is a branch of another: it is not, only when the two carry the same kind of identifier and the
    /// identifiers differ (a BIC is compared by its first eight characters, its institution; a branch is the rest). With no kind in
    /// common nothing can be said against it, so it is accepted.
    /// </summary>
    internal static bool IsBranchOf(object? branch, object? agent)
    {
        var a = Identifiers(branch);
        var b = Identifiers(agent);
        foreach (var kv in a)
        {
            if (b.TryGetValue(kv.Key, out var other) && !string.Equals(kv.Value, other, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }

    private static Dictionary<string, string> Identifiers(object? agent)
    {
        var d = new Dictionary<string, string>();
        var fi = Get(agent, "FinancialInstitutionIdentification");
        var bic = Get(fi, "BICFI")?.ToString();
        if (bic is { Length: >= 8 })
        {
            d["BIC"] = bic.Substring(0, 8);
        }

        var lei = Get(fi, "LEI")?.ToString();
        if (!string.IsNullOrEmpty(lei))
        {
            d["LEI"] = lei!;
        }

        var member = Get(fi, "ClearingSystemMemberIdentification");
        var memberId = Get(member, "MemberIdentification")?.ToString();
        if (!string.IsNullOrEmpty(memberId))
        {
            var system = Get(member, "ClearingSystemIdentification");
            d["CLR:" + (Get(system, "Value") ?? system)?.ToString()] = memberId!;
        }

        return d;
    }

    // A member by name, whether the object is a class or a proxy of the interface.
    private static object? Get(object? o, string name)
    {
        if (o is null)
        {
            return null;
        }

        var p = o.GetType().GetProperty(name);
        if (p is null)
        {
            foreach (var i in o.GetType().GetInterfaces())
            {
                p = i.GetProperty(name);
                if (p is not null)
                {
                    break;
                }
            }
        }

        return p?.GetValue(o);
    }

    internal static bool Has(object? v) => v is not null;

    internal static bool InList(object? v, HashSet<string> names) => v is not null && names.Contains(v.ToString()!);
}
'''

def find_type(idx, name):
    """The id of the message component or choice of this name, for example PostalAddress27."""
    for i, e in idx.items():
        if e["name"] == name and e.get("xmlElementName") == "topLevelDictionaryEntry":
            return i
    sys.exit(f"no component {name} in the pages of the specification")


def is_unmodelled_namesake(model, e):
    """a message definition that shares its name with another one of the census, and is not the one the model carries (its ISO ID
    is not in the interface file): the name alone would generate the other message's validator under it"""
    ids = [c for c in e.get("children", []) if c.get("xmlElementName") == "messageDefinitionIdentifier"]
    if not ids:
        return False
    if sum(1 for o in model.idx.values() if o["name"] == e["name"]
           and any(c.get("xmlElementName") == "messageDefinitionIdentifier" for c in o.get("children", []))) < 2:
        return False
    files = glob.glob(os.path.join(MSGS, "MessageDefinitions", "*", f"I{e['name']}.cs"))
    return bool(files) and not any(f'"{e["id"]}"' in open(f, encoding="utf-8").read() for f in files)


def find_message(idx, identifier):
    """The id of the message definition with this identifier, for example pacs.008.001.14."""
    for i, e in idx.items():
        for c in e.get("children", []):
            if c.get("xmlElementName") == "messageDefinitionIdentifier" and c.get("name") == identifier:
                return i
    sys.exit(f"no message {identifier} in the pages of the specification")


def write_ir(outdir, model, order):
    """<Type>.json for every type: its members as the specification has them, and its rules as rules_ir.type_rules gives them.
    A message that has the same name in two business areas gets the area in the file name."""
    os.makedirs(outdir, exist_ok=True)
    for e in order:
        area = next((c["name"].split(".")[0] for c in e.get("children", []) if c.get("xmlElementName") == "messageDefinitionIdentifier"), None)
        members = []
        for c in e.get("children", []):
            if c.get("xmlElementName") in ("messageElement", "messageBuildingBlock"):
                ref = next((r.get("name") for r in c.get("references", []) if r["relation"] in ("complexType", "type", "simpleType")), None)
                members.append({"name": c["name"], "type": ref, "min": c.get("minOccurs", "1"), "max": c.get("maxOccurs", "n")})
        ir = {"type": e["name"], "area": area, "members": members, "rules": ri.type_rules(e)}
        clash = sum(1 for o in order if o["name"] == e["name"]) > 1
        with open(os.path.join(outdir, e["name"] + (f".{area}" if clash and area else "") + ".json"), "w", encoding="utf-8") as fh:
            json.dump(ir, fh, indent=1, ensure_ascii=False)
            fh.write("\n")


def main():
    global CENSUS, MSGS, PRIM, VAL, RULES_DIRS, PACKAGE
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--census", required=True, help="folder of the saved pages of the specification")
    what = ap.add_mutually_exclusive_group(required=True)
    what.add_argument("--message", action="append", help="identifier of the message, for example pacs.008.001.14; repeat it for several")
    what.add_argument("--areas", help="every message of these business areas, all versions, for example pacs,pain")
    what.add_argument("--type", action="append", help="a message component or choice on its own, for example PostalAddress27 (with what it reaches); repeat it for several")
    ap.add_argument("--rules", action="append", help="folder of the hand-written rules (<Type>Validator.Rules.cs); the validators folder by default")
    ap.add_argument("--scaffold", metavar="DIR", help="write a stub translation, to be filled in, for each rule that is in prose and has none (see the README)")
    ap.add_argument("--ir", metavar="DIR", help="also write the language-neutral IR of every type reached, one JSON file each (see rules_ir.py)")
    ap.add_argument("--package", action="store_true", help="write the files as the package has them: its namespaces and folders (Components, Choices, Codesets, the business areas, Support), with the documentation the build wants; --out is then src/Validation/Validators")
    ap.add_argument("--out", required=True, help="folder to write the validators to")
    ap.add_argument("--messages", default=os.path.join(REPO_ROOT, "..", "iso-20022-messages"), help="clone of iso-20022-messages")
    ap.add_argument("--primitives", default=os.path.join(REPO_ROOT, "..", "iso-20022-primitives"), help="clone of iso-20022-primitives")
    ap.add_argument("--validators", default=VAL, help="folder of the hand-written validators (to reuse those of choices)")
    args = ap.parse_args()
    CENSUS = os.path.abspath(args.census)
    MSGS = os.path.join(os.path.abspath(args.messages), "src", "Messages") + os.sep
    PRIM = os.path.join(os.path.abspath(args.primitives), "src", "Primitives") + os.sep
    VAL = os.path.abspath(args.validators) + os.sep
    RULES_DIRS = [os.path.abspath(d) for d in (args.rules or [VAL])]
    ri.SCAFFOLD_DIR = os.path.abspath(args.scaffold) if args.scaffold else None
    outdir = args.out
    PACKAGE = args.package
    os.makedirs(outdir, exist_ok=True)
    model = Model()
    if args.areas:
        areas = set(args.areas.split(","))
        roots = [i for i, e in model.idx.items() for c in e.get("children", [])
                 if c.get("xmlElementName") == "messageDefinitionIdentifier" and c["name"].split(".")[0] in areas]
    elif args.message:
        roots = [find_message(model.idx, m_) for m_ in args.message]
    else:
        roots = [find_type(model.idx, t) for t in args.type]
    g = Gen(model)
    report = {k: [] for k in ("no_interface", "mismatch", "prose_only", "guidelines", "unsupported", "pending", "known_issues", "generated_rules", "translated_rules", "generated_types", "reused_hand_validators", "hand_rules")}
    RULE_KINDS.clear()
    RULE_CONFLICTS.clear()
    seen, st = set(roots), list(roots)
    order = []
    while st:
        i = st.pop()
        e = model.idx.get(i)
        if e is None:
            report["no_interface"].append(f"{i}: not in the census")
            continue
        if is_unmodelled_namesake(model, e):
            # two message definitions of the specification share a name (an old and a new one); the model has one, the other is not generated
            report["no_interface"].append(f"{e['name']} ({i}): not the message the model has under this name")
            continue
        order.append(e)
        for c in e.get("children", []):
            for r in c.get("references", []):
                if r["relation"] in ("complexType", "type") and r["id"] not in seen:
                    seen.add(r["id"])
                    st.append(r["id"])
    if args.ir:
        write_ir(args.ir, model, order)
    written = {}  # the files of this run (path under --out -> sha256 of the text), for the manifest of --package

    def write(folder, name, code):
        """the prototype's flat folder, or the package's folders (Components, Choices, Codesets, one for each business area)"""
        d = os.path.join(outdir, folder) if PACKAGE else outdir
        os.makedirs(d, exist_ok=True)
        open(os.path.join(d, name + ".cs"), "w", encoding="utf-8", newline="\n").write(code)
        written[f"{folder}/{name}.cs"] = hashlib.sha256(code.encode("utf-8")).hexdigest()

    for e in order:
        isch = e["id"] in model.idx and model.is_choice("I" + e["name"])
        if isch:
            cls, code = emit_choice(g, e, report)
            write("Choices", cls, code)
            report["generated_types"].append(e["name"])
            continue
        res = emit_type(g, e, report)
        if res is None:
            continue
        cls, code, _ = res
        area = cls.split(".")[0] if "." in cls else next((c["name"].split(".")[0] for c in e.get("children", []) if c.get("xmlElementName") == "messageDefinitionIdentifier"), None)
        write(area or "Components", cls.split(".")[-1] if PACKAGE else cls, code)
        report["generated_types"].append(e["name"])
    for t in sorted(g.ext_used):
        if not (t in model.hand and model.hand[t][1] == "Codesets"):
            write("Codesets", t + "Validator", emit_code_validator(t))
            report["generated_types"].append(t)
    report["external_codes_wired"] = sorted(g.ext_used)
    if PACKAGE:
        # shared by every batch and the same in each: the helpers, and one file for each list of codes (so that a later batch adds files
        # and never rewrites the file of an earlier one)
        write("Support", "RuleOps", RULE_OPS.replace(" (prototype).", ".").replace("namespace Gen;", f"namespace {PKG_NS};").replace(
            "// Generated by tools/generator/generate_validators.py", COPYRIGHT + "\n// Generated by tools/generator/generate_validators.py", 1))
        for code, names in sorted(g.lists.items()):
            write("Support", f"CodeLists.{code}", COPYRIGHT + "\n// Generated by tools/generator/generate_validators.py. The codes of the code set " + code + f" that rules list.\n\nnamespace {PKG_NS};\n\ninternal static partial class CodeLists\n{{\n"
                  f"    internal static readonly HashSet<string> {code} = new HashSet<string> {{ " + ", ".join(f'"{n}"' for n in names) + " };\n}\n")
        for key, names in sorted(g.check_names.items()):
            write("Support", f"CheckNames.{key}", COPYRIGHT + "\n// Generated by tools/generator/generate_validators.py. The names that the check of the rule " + key + f" reads (translations/).\n\nnamespace {PKG_NS};\n\ninternal static partial class CheckNames\n{{\n"
                  f"    internal static readonly string[] {key} = new string[]\n    {{\n" + "".join(f'        "{n}",\n' for n in names) + "    };\n}\n")
    else:
        open(os.path.join(outdir, "RuleOps.cs"), "w", encoding="utf-8").write(RULE_OPS)
        cl = ["// Generated by tools/generator/generate_validators.py (prototype). The codes of the code sets that rules list.", "", "namespace Gen;", "", "internal static class CodeLists", "{"]
        for code, names in sorted(g.lists.items()):
            cl.append(f"    internal static readonly HashSet<string> {code} = new HashSet<string> {{ " + ", ".join(f'"{n}"' for n in names) + " };")
        cl.append("}")
        open(os.path.join(outdir, "CodeLists.cs"), "w", encoding="utf-8").write("\n".join(cl) + "\n")
    if PACKAGE:
        # the rules that cannot be checked on the message, in one place that can be read without opening a validator (a later batch adds to it)
        kf = os.path.join(outdir, "known-issues.json")
        issues = json.load(open(kf, encoding="utf-8")) if os.path.exists(kf) else {}
        # a type generated in this run replaces what was listed for it: a rule that is no longer a known issue (it was written by hand, or read) leaves the list
        regenerated = set(report.get("generated_types", []))
        issues = {k: v for k, v in issues.items() if k.split(".", 1)[0] not in regenerated}
        issues.update(report.get("known_issue_details", {}))
        issues = dict(sorted(issues.items()))
        jtext = json.dumps(issues, indent=1) + "\n"
        open(kf, "w", encoding="utf-8", newline="\n").write(jtext)
        mtext = known_issues_markdown(issues)
        open(os.path.join(outdir, "known-issues.md"), "w", encoding="utf-8", newline="\n").write(mtext)
        written["known-issues.json"] = hashlib.sha256(jtext.encode("utf-8")).hexdigest()
        written["known-issues.md"] = hashlib.sha256(mtext.encode("utf-8")).hexdigest()
    if PACKAGE:
        write_rule_settings(outdir, written, write)
    if PACKAGE:
        # the manifest of the generated files: a test checks that none was edited by hand (a later batch adds its files to it)
        mf = os.path.join(outdir, "generated-files.json")
        known = json.load(open(mf, encoding="utf-8"))["files"] if os.path.exists(mf) else {}
        known.update(written)
        with open(mf, "w", encoding="utf-8", newline="\n") as fh:
            json.dump({"generator": "src/Validation/tools/generator/generate_validators.py", "files": dict(sorted(known.items()))}, fh, indent=1)
            fh.write("\n")
    report_dir = os.path.join(REPO_ROOT, "artifacts", "generator-package") if PACKAGE else outdir  # not in the source tree
    os.makedirs(report_dir, exist_ok=True)
    json.dump(report, open(os.path.join(report_dir, "report.json"), "w"), indent=1)
    print({k: len(v) for k, v in report.items()})


CSHARP_KEYWORDS = {"abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked", "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else",
                   "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for", "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock",
                   "long", "namespace", "new", "null", "object", "operator", "out", "override", "params", "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed",
                   "short", "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true", "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using",
                   "virtual", "void", "volatile", "while"}


def write_rule_settings(outdir, written, write, own_file=None):
    """One member of IsoValidationContext for each rule of the specification that has something to control (a setting beyond the severity, which such a rule has too), named as the rule is
    (rule-settings.json keeps the names across batches, so a run of a few areas does not drop the members of the others). A rule with nothing to control has no member and reads nothing.
    The record of a rule and the interfaces it implements are those of its kind, or what rule-types.json says for it (a rule that reads two kinds, or has a record of its own). One method of the
    state for each capability sets it on every member whose settings implement the interface: a `with` on the concrete type of each, so that none can be missed or mistyped."""
    rf = os.path.join(outdir, "rule-settings.json")
    own_file = own_file or os.path.join(HERE, "rule-types.json")
    own = json.load(open(own_file, encoding="utf-8")) if os.path.exists(own_file) else {}
    merged = {n: k for n, k in (json.load(open(rf, encoding="utf-8")) if os.path.exists(rf) else {}).items() if k != "rule"}
    for cname, kind in RULE_KINDS.items():
        if kind == "rule":
            continue
        old = merged.get(cname)
        if old in RANK and kind in RANK:
            kind = max(old, kind, key=RANK.get)
        elif old is not None and kind in RANK:
            kind = old  # the kind of settings of its own wins over one that has only what every rule has
        elif old not in (None, kind) and old not in RANK and cname not in own:
            RULE_CONFLICTS.append((cname, old, kind))
        merged[cname] = kind
    for cname in own:
        merged.setdefault(cname, "own")
    bad = [n for n in merged if not n.isidentifier() or n in CSHARP_KEYWORDS or n in RESERVED_MEMBERS]
    if RULE_CONFLICTS or bad:
        raise SystemExit(f"rule names that cannot be members of the state of the validation: {bad}; rules read as two kinds of settings (declare a record for them in tools/generator/rule-types.json): {RULE_CONFLICTS}")
    merged = dict(sorted(merged.items()))
    jtext = json.dumps(merged, indent=1) + "\n"
    open(rf, "w", encoding="utf-8", newline="\n").write(jtext)
    written["rule-settings.json"] = hashlib.sha256(jtext.encode("utf-8")).hexdigest()
    names = list(merged)
    settings = {n: ((own[n]["type"], own[n]["interfaces"]) if n in own else RULE_SETTINGS[merged[n]]) for n in names}
    lines = [COPYRIGHT, "// Generated by tools/generator/generate_validators.py. One member of IsoValidationContext for each rule of the specification that has something to control, named as the rule is:",
             "// the rule reads all of its state from it, and the ErrorCode of its failures is its name.", "", f"namespace {PKG_NS};", "", "public partial record IsoValidationContext", "{"]
    for n in names:
        t = settings[n][0]
        lines += [f"    /// <summary>The settings of <c>{n}</c>, the rule of that name of the specification (<see cref=\"{t}\"/>); the failures of the rule have it as their <c>ErrorCode</c>.</summary>",
                  f"    public {t} {n} {{ get; init; }} = new();", ""]
    lines += ["    /// <summary>The settings of the rule named <paramref name=\"name\"/>, or <see langword=\"null\"/> when it has none.</summary>",
              "    internal RuleSettings? SettingsOf(string name) => name switch", "    {"]
    lines += [f'        "{n}" => {n},' for n in names] + ["        _ => null,", "    };", ""]
    for method, parameter, interface, assignment, what in SWEEPS:
        swept = [n for n in names if interface in settings[n][1]]
        lines += [f"    /// <summary>A copy in which {what}: {len(swept)} rules of the specification.</summary>", f"    public IsoValidationContext {method}({parameter})", "    {"]
        if "Func<" in parameter:
            arg = parameter.split()[-1]
            lines.append(f"        if ({arg} is null) throw new ArgumentNullException(nameof({arg}));")
        lines += ["        return this with", "        {"] + [f"            {n} = {n} with {{ {assignment} }}," for n in swept] + ["        };", "    }", ""]
    lines += ["    /// <summary>A copy in which <paramref name=\"change\"/> is applied to the settings of every rule whose name <paramref name=\"include\"/> accepts (<c>name =&gt; name.StartsWith(\"Coexistence\")</c>); <paramref name=\"change\"/> returns the kind of settings it was given (<c>settings with { ... }</c>, or a pattern match on the type that it wants).</summary>",
              "    public IsoValidationContext WithRules(Func<string, bool> include, Func<RuleSettings, RuleSettings> change)", "    {"]
    lines += [f'        var c{i} = include("{n}") ? ({settings[n][0]})change({n}) : {n};' for i, n in enumerate(names)]
    lines += ["        return this with { " + ", ".join(f"{n} = c{i}" for i, n in enumerate(names)) + " };", "    }", "}"]
    write("Support", "IsoValidationContext.RuleMembers", "\n".join(lines) + "\n")


def known_issues_markdown(issues):
    """known-issues.md: the rules that no validator checks, one entry for each rule and reason, with the types that carry it"""
    groups = {}
    for key, v in issues.items():
        typ, _, rule = key.partition(".")
        groups.setdefault((rule, v["why"], v["text"]), []).append(typ)
    out = ["<!-- Generated by src/Validation/tools/generator/generate_validators.py. Do not edit: regenerate. -->", "",
           "# Rules of the specification that the message cannot decide", "",
           f"{len(issues):,} rules of the types that have a generated validator cannot be decided on the message. By default they raise no error and no warning: a message the standard",
           "would accept is not refused for a rule we do not understand. Each is **delegated to the caller**: the object it is about is given to `JudgeRule` of the rule in the validation context",
           "(`iso.WithRuleJudgement(...)`, or the member of the rule), which returns what is wrong with it, and each text is a failure. Each is listed once for each rule and reason, with the",
           "types that carry it. The reasons are in `docs/KnownRuleChallenges.md`; the rules that can be written by hand go in",
           "`<Type>Validator.Rules.cs` next to the validator.", ""]
    for (rule, why, text), types in sorted(groups.items(), key=lambda kv: (-len(kv[1]), kv[0])):
        out += [f"## {rule} ({len(types)})", "", f"> {' '.join(text.split())}", "", f"Not checked because {why[:1].lower() + why[1:]}", "",
                "Types: " + ", ".join(f"`{t}`" for t in sorted(types)), ""]
    return "\n".join(out)


if __name__ == "__main__":
    main()
