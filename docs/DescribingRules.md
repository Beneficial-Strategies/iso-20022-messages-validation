# What does a validator enforce?

`DescribeRules()` answers "what specifically are you validating?". It is an extension method of any validator of this package, and it lists, one row for each, everything the validator enforces on a message or a
component, down through every component and choice beneath it. It is for showing a person what is checked (a button that says *show every test applied*), and it is how the counts of
[MessageCoverage](MessageCoverage.md) are proved.

```C#
using BeneficialStrategies.Iso20022.Messages.Validation;

var validator = new Header31Validator();            // or one taken from the container
IReadOnlyList<EnforcedRule> rules = validator.DescribeRules();

foreach (var rule in rules)
    Console.WriteLine($"{rule.ReadablePath}: {rule.Description}");
// Message Function: is required
// Message Function › Function: is not enforced as required: an unset code reads as the first code of the set
// Message Function › Function: is one of the 37 values of MessageFunction11Code
// Message Function › ATM Service Code: is 1–35 characters
// Protocol Version: is required
// Protocol Version: is 1–6 characters
// ...
```

## What a row says

| Member | What it tells |
|---|---|
| `Path`, `ReadablePath` | where, from what was described: `Header.MessageFunction.Function`, and in the names the specification gives the members: `Header › Message Function › Function` |
| `Property`, `DeclaringType` | the member the rule is about, and the type that has it |
| `EnforcedBy` | `TypeSystem` (the type of the member refuses the value when it is made: a length, a pattern, a code set), `Validator` (a rule of a validator: a mandatory member, the number of items, the variants of a choice) or `SpecificationRule` |
| `Kind` | `Required`, `ItemCount`, `Length`, `Format`, `CodeSet`, `Range`, `Choice` or `SpecificationRule` |
| `RuleName`, `Description` | for a rule of the specification, its name and its text in the specification; for the others, the rule in words |
| `AllowedValues` | the codes of a code set, as they are written in a message |
| `Status`, `Reason` | `Enforced`; `Delegated` (the rule is given to the caller: `JudgeRule` or `CheckGuideline`; it enforces nothing until the caller supplies one; the reason says why the message cannot decide it); or `NotEnforced` with why: a rule of the specification that never applies to the type, or a required code that cannot tell *unset* from its first value |
| `Conditional` | the rule applies only when a condition of the validator is so |

## How it is found

By reflection alone, on a validator that is already made: nothing is validated and no data is read.

* **The validator**: its rules (`CreateDescriptor()` of FluentValidation) and the validators it holds for the members that are components and choices, the very instances it was made with. A rule that
  is a lambda cannot be read, so the generated validators carry the rules of the specification as attributes (`[SpecificationRule]`, `[DelegatedSpecificationRule]`, `[UncheckedSpecificationRule]`), and the rules a reader needs to see (the
  number of items, a member that is not its default value) are components of FluentValidation of their own (`ItemCountPropertyValidator`, `NotDefaultValuePropertyValidator`).
* **The types**: the length, characters, pattern and digits that the primitives refuse, and the codes of a code set.

A **choice** lists every variant: an instance has one of them, and each is enforced when it is. A **collection** is listed once, as for one item, whether it has none or a hundred. A component that contains
itself is walked once. The same component used in two places is listed in both: they are different members of the message.

## In a context

`validator.DescribeRules(iso)` describes the validator in a given state of the validation (`IsoValidationContext.Default`, or the one the caller configured): each row has the **severity** its rule has there
(`Severity`), a rule that is turned off is `TurnedOff`, a rule that is delegated to the caller says whether the caller supplied its delegate (`CallerSupplied`; without one it enforces nothing), a
guideline says so (`Guideline`), and each custom validation of the state is a row of its own (`EnforcedBy.CustomValidation`). A state that a message updater changes for each message is described as it is given.

A validator you write yourself, or a custom validation added to the state (`docs/CustomizingValidation.md`), is described by what FluentValidation shows of it.

## Proving the numbers

`DescribeRulesTests.TheCountsOfTheCoveragePages_AreWhatTheCompiledValidatorsEnforce` takes every message of [MessageCoverage](MessageCoverage.md), asks its compiled validator what it enforces and compares the
count with the page. The pages are written by `tools/generate_message_coverage.py`, which reads the sources and knows nothing of reflection; the two are independent, and they agree for all of the messages.
