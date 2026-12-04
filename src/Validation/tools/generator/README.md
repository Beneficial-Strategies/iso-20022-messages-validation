# The validator generator

Writes the validators of the interfaces from the ISO 20022 specification, as plain C# that a reader can follow: **no abbreviated validators;
every interface has one, derived in full from the specification** (#19). The validators of every message of `pacs` and `pain`, in every
version, are generated with it and checked in (`--package`, below); the guidance for working with it is in `docs/Validators.md`.

## What it does

`generate_validators.py` takes a message (for example `pacs.008.001.14`), finds everything the message reaches, and writes one
validator per message and component:

* the structure: a required member is checked (`NotNull`, or `NotDefault` for a struct), a collection that needs an item is
  checked for one, each child gets its own validator (injected, with a constructor that builds the defaults);
* a member whose type is an open code (one of the 171 code types whose values come from outside the model, `IIsoExternalCode`) is
  checked by the validator of its code set, which is injected; the generator writes that validator too, unless one is hand-written. It
  reads the registry of the code set, so `AddIso20022LiveExternalCodes()` checks it against the live list. The code types that are
  enums are closed by the type and need nothing;
* a choice is validated alternative by alternative (`<Choice>_Validator`, an `InlineValidator` per alternative registered with
  `SetVariantValidators`), from the variant interfaces of the model: the `Value` of an alternative is required when the interface
  says so and is checked by its own validator, and so is any other member of it. The hand-written choice validators were mostly empty
  (46 of 62), so they are no longer reused;
* every constraint of the specification that has a machine-readable expression (a `RuleDefinition`), as a rule that carries the
  ISO name of the constraint, a reading of it in one line, and the specification's own text in the comment and the message;
* every constraint that has no expression (a rule in prose, or a guideline) as a comment with its text, and a line in
  `report.json`: it is **not** implemented, and the report says so. These are written by hand, once for each distinct text.

The output is a set of files meant to be **checked in**: a regeneration is a diff in git, one file per type, so that a change
for one message can be seen to touch another. The loop variables are numbered again in each file for that reason, and two runs
give identical files.

## Front end and back end

The generator is in two parts. `rules_ir.py` is the **front end**: for each type it gives, as plain data, the members as the
specification has them and each rule (the specification's expression, or its reading of the prose from `translations/`, or a
guideline), with no C# in it. The format is described at the top of that file. `generate_validators.py --ir DIR` writes it, one
`<Type>.json` per type (`<Type>.<area>.json` for a message of the same name in two business areas). `generate_validators.py` is the C#
**back end**: it reads those records and the interfaces of the model, and writes the validators. A back end for another language
needs the records and its own mapping from the specification's types to the language's; the meaning of every operator and the
decisions on absence, presence and `[*]` are in this README and in `docs/KnownRuleChallenges.md`. Moving the generator to the
front end changed no generated file (the output of all 214 pacs and pain messages is byte-identical).

## Rules read from the prose

Most of the rules that the specification gives only in prose are plain: one element is present or absent depending on another, two
are not both present, an amount is the sum of the items, a currency is one in all items. Those are **read once** from their text, by
a person or an AI that understands the rule, and the reading is kept as data in `translations/<RuleName>.<hash>.json`: the rule
name and text, a one-line reading, and the rule in the same terms the specification's own expressions use (`Presence`,
`Absence`, `EqualToValue`, ... and one more of ours, `SameInAll`, for "the same in all occurrences"; `when` is the condition, `must`
the consequence). The generator turns it into C# like any other expression, and says in the generated file that the rule is
read from the prose and where.

The vocabulary of a reading is the specification's own (`Presence`, `Absence`, `EqualToValue`, `DifferentFromValue`, `EqualToNode`,
`DifferentFromNode`, `WithInList`) and nine of ours: `NotZero` (a number is not zero), `EqualsSum` (a value is the sum of the `+path` and `-path` terms on the right; amounts of different currencies are not added), `StartsWithOne` (a text starts with one of the prefixes, comma-separated, compared exactly), `SumAtMost` (the values at a path over a collection sum to at most a number; the failure names the collection and the sum), `AtMostOne` (at most one occurrence of a collection is any of the alternatives of a choice named by the paths, or has the value in `path=CODE`; the generated rule names each occurrence after the first and the first one; what is "the same occurrence" is `IsoValidationContext.OccurrenceKey`, by default every item is its own), `SameInAll` (the same value, for example a currency, in all items), `AllDifferent` (the values at a path, over all the items of a collection, are pairwise different; an absent value is not one), `CountEquals`
(a number of occurrences) and `IsBranchOf` (an institution is a branch of another, an error only when both carry the same kind of
identifier and they differ). A rule has `must` (the consequence) and optionally `when` (the condition); `each` names a collection,
and then `eachWhen` and `must` are read on the same item (so "in each transaction, if A then B" is not read across transactions).
Four flags settle what the specification's text does not: `alternatives` (the same rule where the element is elsewhere in another
version of the type), `lenient_codes` (the rule lists codes of the newest code set, and an older version of the type lacks some: a
code the type cannot hold is never the value), `lenient_variants` (the same for the alternatives of a choice: one the choice of this version of the type does not have is never there), and `vacuous_without_condition_element` (the condition names an element the type
does not have, so the rule never applies). A file with `known_issue` is a rule that cannot be checked on the message (it is listed in
`docs/KnownRuleChallenges.md`, and is neither an error nor pending).

* The file name is the rule's name and a hash of its text, so **a change in the specification's text makes the reading stop
  applying** (the rule is pending again) instead of silently applying to a rule that has changed.
* The same text is read once, however many types carry it. If a reading does not fit a type (the text names an element that the
  type does not have, which is a mistake in the specification's text for that type), the rule stays pending for that type, with
  the reason, and is settled there by hand.
* A rule that cannot be a reading but can be checked is written in C# (next section; a file with `"hand": "why"` says so).
* A rule that is the same on many types and walks the whole object is a **named check**: the file has `"check": "<method of CoexistenceChecks>"`, optionally
  `"state": "<delegate of IsoValidationContext that must say so>"` and `"except": [paths the check leaves out]`, and the generator emits a rule that runs the
  check when the state says so and names each field it refuses (`CoexistenceCharacterSetXRule` is the example). It is counted as read from the prose.
* A named check may also take the state of the validation (`"context": true`: it is given the settings of the rule, `rule`, as `MisplacedValueChecks` is, which asks `ReportMisplacedValue` of them), name a property its detail ends with (`"related": true`: the failure says where a value belongs), and report as a warning (`"severity": "Warning"`, for a heuristic). `"check"` names a method of `CoexistenceChecks`, or `Class.Method` for another class of `Context/`.
* **A new rule in prose** (a snapshot added a type, or changed a text) is pending. `generate_validators.py ... --scaffold DIR` writes
  one stub per such rule into `DIR`, already named as the generator looks for it: the exact text, the first type that has it (and
  `also_in`), that type's members with their cardinalities, and an empty `rules`. To settle it: write `reading` and `rules` (or
  `known_issue`, or `hand`), move the file into `translations/`, run the generator and the oracle, and add a test for the reading.
  `rule_coverage.py --list pending` shows what is left. The stub is not read until it is in `translations/`.
* Each reading is reviewed against its text before it is kept, and the validators that use it get tests when they replace the
  existing ones.

## Writing the package (`--package`)

`--package --out src/Validation/Validators` writes the files as the package has them, in place of the hand-written ones: a component in
`Components/` (namespace `...Validation.Components`), a choice in `Choices/` (`...ChoiceValidators`), a message in the folder of its
business area, a code set in `Codesets/`, with the copyright line, the specification's definition as the remarks, and the documentation
that the build demands. Also written:

* `Support/RuleOps.cs`, the helpers the generated rules read through (tested by `tests/Validation.Tests/Support/RuleOpsTests.cs`), and
  `Support/CodeLists.<CodeSet>.cs`, one file for each list of codes a rule names. A later batch adds files here and never rewrites one.
* `generated-files.json`, the SHA-256 of each generated file. `GeneratedValidatorsTests` fails for a file that was edited by hand and
  for a generated file that is not in the list. A change is made in the generator or in `translations/`, and the files are regenerated.
  A run adds its files to the list, so the batches add up.
* `artifacts/generator-package/report.json`, the report of the run (not in the source tree).

A batch is a message of the package with everything it reaches:

    python3 generate_validators.py --census DIR --message pain.014.001.12 --package --out ../../Validators

then `dotnet build -c Release`, `dotnet test -c Release --no-build`, and `run_oracle.py` for the generator's own checks. A generated file
replaces the hand-written one of the same name; a hand-written validator that the batch does not reach stays as it is. The rules a batch
adds to a type that had them by hand are listed in the pull request, with a test for each.

## What is written by hand

Some rules cannot be generated: the 1,000 or so whose only statement is prose, the 28 whose expression is a phrase, a few that
refer to an element the type does not have (the rule is of the message that contains it), and a few written as text instead of a
rule definition. They are **not left out**: each is written by hand, once, from what it means.

Every validator of a type in the package (`--package`) is generated as a `partial` class that ends its constructor with `AddHandWrittenRules()`, whether or not a rule needs it today, so that a rule written by hand later is a new file and changes nothing generated (the prototype makes a class partial only where a rule needs it). The hand-written
rules are in `<Type>Validator.Rules.cs` next to it, which the generator never touches, so git shows what was generated and what
was written by a person, rule by rule. The rule keeps the ISO name (`.WithName("ChargesAccountAgentRule")`), and that name is how
the generator finds it: a rule it does not generate and does not find there is **pending**, listed in `report.json` and marked
`NOT IMPLEMENTED` in the generated file. A validator with a pending rule is not complete, and is not put in the package.

A rule that cannot be checked on the message at all is not an error and not a warning: it is a `known_issue`, listed in `docs/KnownRuleChallenges.md`.
In the package they are also written to `Validators/known-issues.md` (and `known-issues.json`, which a later batch adds to): one entry for each rule and reason, with its text and the types that carry it, so that they can be read without opening a validator.

A component can be generated on its own (`--type PostalAddress27`, with what it reaches), for finishing a validator that already exists.

## The reading of the rule language

The 7,500 expressions of the specification use eight rule types (`Presence`, `Absence`, `EqualToValue`, `EqualToNode`,
`DifferentFromValue`, `DifferentFromNode`, `WithInList`, `NotWithInList`) in two shapes. The reading used:

* `SimpleRule`: `mustBe` always holds. `ComplexRule`: if `onCondition` holds, `mustBe` holds. The connector (`AND`, `OR`) of a
  section joins its rules.
* `Presence` / `Absence`: the element is there / is not (for a collection, any item / no item).
* A path with `[*]`: the rule holds for **every** item (`Absence` of `A[*]/B` is "no item has a `B`"); `[1]`: the first item.
* `sum of` and `number of occurrences of` on the right of `EqualToValue`; `@Currency` is the currency of an amount.
* `WithInList`: the code is one of the codes of the named code set.

Three phrasings of a count (`number of occurrences of X`, `Number Occurrences X`) are read as the number of items. An expression that
compares with a **phrase** (`Branch of DebtorAgent`, 28 times in the data) describes the rule instead of stating it; compared
literally it would refuse every message, so it is not generated, and the report lists it as unsupported (a rule to write by hand).

This is a reading, checked against the hand-written validators below; it is not confirmed by the authors of the specification.

## The data

The generator reads the pages of the specification that the ISO 20022 MCP server serves as resources:
`iso20022://dictionary/<MessageComponent|ChoiceComponent>/details?take=2000&includeDefinition=true` (following `page.nextUri`)
and `iso20022://element/<business area id>/details?take=2000&includeDefinition=true` for the messages of each area. The pages
over 100 KB are saved to a file by the client; `save_census_page.py <file> <name>` copies one into the folder given as
`--census` and prints the address of the next page. The pages are not in this repository.

## Checking it

`run_oracle.py` runs the **hand-written tests** of `tests/Validation.Tests` against the generated validators, in a scratch
project under `artifacts/`. A test that fails is a difference between a hand-written validator and the specification (or a
generator bug), and each has to be read. `known_differences/<message>.tsv` (absent when there is none) lists, with the reason, the ones that are understood;
the run fails on any other, and on a listed one that stops failing.

All 214 messages of `pacs` and `pain` (1,095 types) generate and compile together, and the oracle runs 1,042 tests (6 of them of the helpers in
`tests/Validation.Tests/Support/`, 162 of the behavioural cases of the prose readings, below): all pass, with no known difference. The
hand-written validators the generated ones replaced differed from the specification (rules they lacked, an amount of zero they refused,
guidelines they enforced), and the tests of each were corrected, batch by batch, with the reason in the pull request; the lists
`known_differences/<message>.tsv` are empty and so removed (the mechanism stays for the next area). `head.001.001.02` (the business
application header, which has no hand-written validators at all) generates and compiles, including the validators of four open codes
that were generated.

### Behavioural cases of the readings

The hand-written tests say little about a reading, since most of the rules read from prose never had a test. `reading_cases.py` makes
the tests from the IR. For each reading, on up to two types that carry it (and on each of its `alternatives`), it makes small
objects over just the elements the rule names (present, absent, equal to a literal of the rule, another value, items of a
collection in number 0 to 3, one alternative of a choice), and says for each whether the reading holds. That verdict comes from
`evaluate` in the same file, which reads the IR directly on the tree and shares no line with the C# the generator writes. The
`ReadingCasesTests` of `oracle_tests/` builds each object (through the JSON of the interfaces, with the sample values of
`iso-20022-messages-samples`) and runs the generated validator: the rule must be broken exactly when the case says so. `run_oracle.py` does all
of this. A case that sets a code the version of the type does not have is not run (the reading says such a code is never the value); the
count of those is in the output of each test.

For `pacs` and `pain`: 118 of the 120 distinct readings have cases, 162 types, 3,139 cases, 3,098 of them run, and none differs. The two
without are the two texts of `ChargesAccountAgentRule`, which compare two agents with `IsBranchOf` (the helper has its own tests, `RuleOpsTests`). What the
cases check is that the C# does what the reading says. Whether the reading is what the text means is for a person: `cases.md`
(written beside `cases.json`) lists each rule with its text, its reading and three valid and three refused cases in words.

Of the 7,525 expressions in the specification, 7,438 (98.8%) generate. The rest are the hand-written group above.

A rule that names an alternative of a choice (`DeliveryMethod/Code`) is read as the variant interface of the choice
(`DeliveryMethod as Choices.ChequeDeliveryMethod1Choice.ICode`) and, when compared with a value, by its `Value`.

```
python3 run_oracle.py --census <folder of the pages> --message pacs.008.001.14 \
    [--messages <clone of iso-20022-messages>] [--primitives <clone of iso-20022-primitives>]
python3 -m unittest -q test_generator
```

## Not done

* The facets of the simple types (not in the data; the types check them themselves).
* The areas other than `pacs` and `pain` (each is generated in turn), the choices' own constraints (none seen), the hand-written rules
  themselves (none is needed so far), and the index that lets the dependency injection load the messages a consumer names, with what each needs.

## How much is implemented

`python3 rule_coverage.py --census <pages> --areas pacs,pain` counts the rules of the messages of those areas (all versions) and what
the generator does with each: generated from the specification's expression, read from its prose, a known issue, or still to do. It
also counts the members that the types check by themselves. `--list prose` lists the rules still in prose, one text per line.
The reading of the results is in `docs/KnownRuleChallenges.md`.

## The state of the validation: one member for each rule that has something to control

A rule that reads a setting (`AtMostOne`, `AllDifferent`, `SameInAll` read the occurrence key; a named check with `"state": "Iso15022CoexistenceEnabled"` reads the coexistence switch; one with
`"context": true` reads the misplaced-value filter; a rule written by hand reads what it names) reads it from the member of `IsoValidationContext` that has the name of the rule, and nothing else.
The generator writes a lambda of such a rule starting with `var rule = ctx.Iso().<RuleName>;` and returning when `rule.Severity` is `None`, and its failures carry that severity (`RuleOps.Report`).
The settings a rule reads decide the record of the member and the interfaces it implements (`RULE_SETTINGS` in the generator: `CoexistenceRuleSettings`, `OccurrenceRuleSettings`, `MisplacedValueRuleSettings`); a rule that reads two kinds, or has a record of its own, declares it in `tools/generator/rule-types.json` (`{"RuleName": {"type": "RuleNameSettings", "interfaces": ["ISeverityChangesRuleBehavior", ...]}}`) and writes the record. A rule that reads nothing has no member and reads nothing from
the state. A rule name that two readings give different kinds, with no declaration there, fails the run. The members, `SettingsOf`, `WithRules` and one method for each capability interface (`SetAllSeverity`, `WithCoexistence`, `WithOccurrenceKey`, `WithMisplacedValueFilter`, each a `with` on the concrete settings of every rule that implements it) are written to
`Validators/Support/IsoValidationContext.RuleMembers.cs`, and the names to `Validators/rule-settings.json`, which a run of a few areas adds to and never shortens. The name of a rule is an identifier
(`rule_identifier`: the trailing space of one rule is dropped, the sentence that names another becomes `SecuritiesLendingAndTransactionAmount`).
