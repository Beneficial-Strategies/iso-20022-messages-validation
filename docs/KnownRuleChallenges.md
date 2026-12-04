# Rules of the standard that are hard to implement

What we know about the rules of ISO 20022 that this package cannot yet check completely, and why. It is the source of the
"known issues": when every validator has been generated, each entry below that is still open becomes an issue, one per rule or one
per group of rules with the same profile.

**Every rule below is delegated to the caller.** A rule that the message cannot decide, and every guideline, is given to a delegate of the validation context: `JudgeRule` (`iso.WithRuleJudgement(...)`) for a rule, `CheckGuideline` (`iso.WithGuidelineCheck(...)`) for a guideline, each with the object being examined and the object that holds it; each text returned is a failure (a guideline's, a warning by default), and an empty result is a pass, which is the default. The tables below say why the message cannot decide them.

The numbers are produced by `src/Validation/tools/generator/rule_coverage.py` from the specification as the ISO 20022 MCP server
serves it (snapshot of 2026-09-04). Run it again before a release; do not edit the numbers by hand.

## Scope of the first release: acmt, admi, auth, caaa, caad, caam, cafc, cafm, cafr, cain, camt, canm, casp, casr, catm, catp, colr, fxtr, head, nvlp, pacs, pain, reda, remt, secl, seev, semt, sese, setr, supl, trck, trea, tsin, tsmt and tsrv

Every message of the business areas `acmt`, `admi`, `auth`, `caaa`, `caad`, `caam`, `cafc`, `cafm`, `cafr`, `cain`, `camt`, `canm`, `casp`, `casr`, `catm`, `catp`, `colr`, `fxtr`, `head`, `nvlp`, `pacs`, `pain`, `reda`, `remt`, `secl`, `seev`, `semt`, `sese`, `setr`, `supl`, `trck`, `trea`, `tsin`, `tsmt` and `tsrv`, in every version the model has (3,339 message definitions in all),
and every component and choice they reach: **21,850 types**. The rest of the standard follows.

## What is counted

* A **constraint** is anything the specification attaches to a message, component or choice as a rule. A **guideline** is advice,
  not a rule a message can break (the name ends in `Guideline`). The UI layer is presumed to follow the guidelines, so they are
  credited and not counted as rules (468 in this scope).
* A **rule** is a constraint that is not a guideline. It is counted once for each type and version that carries it, because that is
  what a validator checks.
* The **facets of the simple types** (length, pattern, range, the codes of a code set, the currency of an amount) are checked by the
  types themselves, by their constructors, and are credited as their own line.
* Everything else in the structure (a member is required, a collection has at least or at most n items, a member is validated by
  its own validator) is checked by the generated validators.

| | |
|---|---:|
| **Rules of the specification** (guidelines excluded) | **15,369** |
| Implemented, from the specification's expression | 7,408 |
| Implemented, read from the specification's prose (`translations/`) | 4,228 |
| Implemented, written by hand (`<Type>Validator.Rules.cs`) | 2 |
| **Implemented** | **11,638 (75.7%)** |
| Not checkable on the message: the known issues of this file | 3,731 (24.3%) |
| Still to do | 0 |
| | |
| Guidelines, credited to the UI layer | 1,771 |
| Members checked by the type system (facets, codes, currencies), over 1835 simple types | 48,705 |
| Members checked by the validators (required, multiplicity, validator of their own) | 82,205 |

Run `rule_coverage.py --areas acmt,admi,auth,caaa,caad,caam,cafc,cafm,cafr,cain,camt,canm,casp,casr,catm,catp,colr,fxtr,head,nvlp,pacs,pain,reda,remt,secl,seev,semt,sese,setr,supl,trck,trea,tsin,tsmt,tsrv` for the figures; do not edit them by hand. For the whole standard (15,747 rules) the same
script says 50.6% are implemented so far.

## The sentence for the release

> Of the **15,369** rules specified in the standard for payments, cash management, ATM, card, collateral, trade services, securities clearing, reference data, foreign exchange, account management, authorities and administration (acmt, admi, auth, caaa, caad, caam, cafc, cafm, cafr, cain, camt, canm, casp, casr, catm, catp, colr, fxtr, head, nvlp, pacs, pain, reda, remt, secl, seev, semt, sese, setr, supl, trck, trea, tsin, tsmt and tsrv), **5,870** cannot easily be implemented because of
> interpretive or derivative challenges. This represents **26.0%** of the rules. The type system enforces a further 48,705 members
> (the formats, lengths and code sets of the standard), and 1,771 guidelines are left to the user interface. The rules for these will
> be tightened over time, with 100% the eventual goal.

The 3,731 are the known issues, below; nothing is left to do. The numbers are the script's, at the snapshot date.

## The rule for a known issue

**A rule we cannot check on the message does not produce an error, or a warning.** A message that the standard would accept must not
be refused for a rule we do not understand. A rule we can only check in part is checked only where it can be decided (a branch of
an agent is an error only when both carry the same kind of identifier and they differ). Everything we do not check is written in
this file, and as a comment in the validator.

A reading that we have written ourselves (`translations/`) is held to the same standard: reviewed against the text, tested (`reading_cases.py`: 118 of the 120 distinct readings, 3,139 cases, run against the generated validators, none differs), and
when it is doubtful moved here and relaxed, not kept as an error.

## The known issues of acmt, admi, auth, caaa, caad, caam, cafc, cafm, cafr, cain, camt, canm, casp, casr, catm, catp, colr, fxtr, head, nvlp, pacs, pain, reda, remt, secl, seev, semt, sese, setr, supl, trck, trea, tsin, tsmt and tsrv (3,731)

| Rule | Where | Why it cannot be checked |
|---|---:|---|
| `SupplementaryDataRule` "may not be used without the explicit approval of a SEG" | 1 | Governance, not data. |
| `UnderlyingCustomerCreditTransferRule`, `UnderlyingFinancialInstitutionCreditTransferRule` "can only be present if present in the original transaction being returned" | 7 | Needs the original transaction, which is not in the message. |
| `Grouping1Rule`, `Grouping2Rule` | 4 | Never apply: their condition is about `GroupHeader/Grouping`, which `GroupHeader45` (creditor payment activation request, V01 and V02) does not have. |

## Defects of the specification

These are mistakes in the specification's own data, found while reading every expression. Each needs a ruling, and some should be
reported to the maintainers.

| What | Count | State |
|---|---:|---|
| The expression compares a value with a **phrase** that describes the rule (`Branch of DebtorAgent`, in `ChargesAccountAgentRule`) | 28 | open: a rule about two agents (see below) |
| A text names an element with a **spelling that the maintainer ruled is the type's** (`Nett`/`Net`, `Additionnal`/`Additional`, `Additionalnformation`, `DeclarationlDetails`, `StatusReaon`, `Requester`/`Requestor`, `Adminstrator`, `Usedfor`/`UsedFor`) | 51 read so far | read as the type's element, where every type that carries the text has it; where the corrected name is another word (`SubBalance` for `Holding`), or not every type has it, it stays a known issue |
| An expression names a member with a **misspelling** (`ReversedInterbankSttlementAmount`, `ReturnedInterbankSttlementAmount`) | 27 | read as the real member, by an explicit list in the generator |
| The `expression` field is **text or blank**, not a rule definition | 34 | open: read from the text |
| The text or expression names an **element the type does not have** (the text is copied from another version: `Cancellation(*)` in a type that has `Modification`) | 25 | open: settled type by type |
| `Grouping2Rule` (creditor payment activation request, V01 and V02) is conditioned on `GroupHeader/Grouping`, which that group header does not have (copied from pain.001/pain.008) | 2 | known issue: it never applies; report to the maintainers |
| `SettlementMethodRule` in `FIToFIPaymentReversalV01` is written for a later version, where the original message name is per transaction; here it is once for the message | 1 | read at `OriginalGroupInformation` (alternative reading) |
| `CashAccountServicerRule` names `AccountOwner` where `CashAccountServicer` is meant | 2 texts | needs a ruling |
| A rule of the containing message is on a **component** (`TransactionInformation` in `UnderlyingTransaction1`) | 12 | open: belongs at the message |
| The code of a rule is **not in the model's code set** (`CRQB`, `QRQC` of `IssuanceType1Code`) | a few | open |
| An expression's path goes **through a code** (`TransferStatus/Status/Status`) | 4 | open |
| The **expression and the text of a rule disagree** (`GroupReturnAndReturnReasonRule`: the expression adds a condition, "AdditionalInformation present", that the text does not have; the generated rule follows the expression and so never fires) | 1 found | open: found only where a hand-written test caught it |
| A **guideline reads as a rule** ("must equal the number of occurrences", "must not be repeated") | 10 (2 texts) | credited to the UI layer, as for all guidelines; to raise with the maintainers |
| `[*]` in an expression is read as "every item" (and, for presence, "there is an item"); **not confirmed** with the authors of the standard | all | to confirm |

## Interpretive challenges

Rules whose satisfaction cannot (or cannot completely) be measured on the message.

* **Bilateral agreement.** "Unless bilaterally agreed between the Sender and Receiver, ... must not contain information that can be
  provided in a structured field" (`AdditionalDetailsRule`, `AdditionalReasonInformationRule`, `DenominationRule`, `AdditionalInformationRule`: 34 texts). Whether anything was agreed is
  outside the message, and whether a free text "could be provided in a structured field" is a judgment about meaning. **Done in part, as a warning**: where the free text holds a value
  that looks like the value of a field next to it (a BIC, an IBAN, an LEI, an ISIN, a UUID; the siblings, the members of sibling components and the variants of sibling choices), the
  validator warns, saying where in the text the value is and which field it belongs in, and never what it is (issue #102). The caller says what is reported
  (`ReportMisplacedValue` of the rule, which is asked for each match with its type, place and target; on by default), which is also how "bilaterally agreed" is expressed. A BIC has
  no check digit and every uppercase word of 8 or 11 letters has its shape, so a BIC is taken only where it is the whole text; the others are found among words. 20 of the 34 texts are read
  (456 types); 14 are not: 7 name a member with a spelling defect (`SubBalanceAdditionnalDetails`, `DeclarionDetails`, `Additionalnformation`) and 7 add an exemption ("advised differently in
  the element definition") that the message does not carry.
* **"Only a single occurrence of A or B may be present"** in a collection that repeats (`SecondLevelTax2Rule`, `NetDividendRate2Rule`, `GrossDividendRate3Rule`, ... 15 texts, 164 types, and the 16 read before). The text
  does not say what makes an occurrence the same as another. **Read as the plainest meaning, and configurable**: by default at most one item of the collection is one of the named
  alternatives (the other alternatives repeat freely, as the sibling rule "if repeated, the rate types must all be different" requires); the caller can say what counts as the same occurrence
  (`OccurrenceKey` of the rule, which returns a key whose own equality decides, asked with the rule, the collection and the item), and so can change it for one counterparty
  (`UpdateContextForMessage`). The same key serves "all different" rules, where the default key is the text of the value. A text whose alternatives are named with a typo that is not one of the
  ruled spellings (`GrossGrossDistributionRate`) stays a known issue, and so do the two texts about the legs of a switch.
* **"The use must be pre-agreed"** (`InvestorCapacityRule` 76 types, `OtherProcessingRule` 15, `LinkedQuantityRule` 19, `SettlementDetailsRule` 150: 260 types, issue #110). Whether an agreement exists
  is not in the message, so the caller tells. **Read and configurable**: each element the text names (`InvestorCapacity`, `OtherProcessing`, `LinkedQuantity`; for `SettlementDetailsRule`,
  whose text names no element, each element of the type that is in use) is given to `CheckAgreement` of the rule, with the rule, the type, the element and what the message provides there; each text it returns is a failure that names the element.
  Two steps: `BilateralAgreementsEnabled` of the rule (`iso.WithBilateralAgreements(false)`) comes first, and where it is false any use of the element is a failure, "Data not allowed when bilateral agreements not enabled", without asking `IsAgreed`; where it is true, `IsAgreed` is given what the message provides (`Value`) and says whether the agreement allows it. The default is that agreements are enabled and everything is agreed, so the rule never fires until a caller says otherwise (`iso.WithAgreement(...)` for every such rule, or the member of one rule, per counterparty in
  `UpdateContextForMessage`). Also read the same way: `SettlementDetailsElementsUsageRule` (16 types; like `SettlementDetailsRule`, every element of the type in use), `QuantityRule` (11; the element `Quantity`) and `SubSafekeepingReportingRule` (25; the component itself is the element: where bilateral agreements are enabled the caller is given the sub-account and returns what is wrong with it).
* **"The supplementary data must not hold information about a transaction, a party or a benchmark"** (`SupplementaryDataRule`, 236 types). Whether a block is about a transaction is a matter of
  meaning, so the caller judges. **Configurable**: each block of the message's `SupplementaryData` is given to `CheckSupplementaryData` of the rule (with the rule, the type and the block), and each text
  it returns is a failure that names the block (`SupplementaryData[1]`). The default returns nothing, so the rule passes until a caller supplies a judgement (`iso.WithSupplementaryDataCheck(...)`, or the
  member of one rule, per counterparty in `UpdateContextForMessage`). The rule that says the component itself needs the approval of a SEG stays unchecked (`SupplementaryData1`): it shares the
  name, so reading it too would give the caller every block twice.
* **A branch of the same agent.** `ChargesAccountAgentRule` (26 types): the charges account agent "must contain a branch of the
  debtor (creditor) agent". Measurable when both agents carry the same kind of identifier (BIC, clearing member, LEI) and partly
  when not. **Done in part**: an error only when both carry the same kind of identifier and the institutions differ (a BIC by its first eight characters; an LEI; a clearing member of the same system); silent otherwise.
* **References "in line with" something else** (`ReferenceRule`, 13 types): depends on the message the reference points to.
* **Governance, not data.** "May not be used without the explicit approval of a SEG", "SMPG has published market practice
  recommendations": not measurable. Known issue, silent.
* **A live register.** "The market identification code must be an active market at the time of reporting" (`ValidMICRule`): needs
  the register of MICs as an external source (the mechanism exists, `AddIso20022LiveExternalCodes`; the host does not serve that list).
* **ISO 15022 coexistence.** "During ISO 15022 - 20022 coexistence, Amount length must not be greater than 15" and the character-set
  rules: measurable, but they apply only to messages in a coexistence with the older standard, which the message does not say, and whether and
  until when an organization communicates in both is its own decision: the package presumes no date. They read the state of the validation
  (`Iso15022CoexistenceEnabled`, a `bool` on the member of each such rule, off by default and set for a sender by the updater of the message; see `docs/Validators.md`) and are checked when the application turns it on.
  Written so far: `CoexistenceCharacterSetXRule` on the 196 messages that carry it (every text field of the message uses only the characters of the ISO 15022
  character set X; the text lists no digits and no space and has braces that the set does not, so we apply the set it means, on the maintainer's ruling,
  issue #94, and the code says so); `CoexistenceIdentificationRule` on the 383 types that carry it (the transaction and document identifications and references are
  at most 16 characters, the length of an ISO 15022 reference; the text names no field, so the fields are the 37 member names that the maintainer ruled on, issue #93,
  declared once in `translations/CoexistenceIdentificationRule.*.json`, and 12 exact `Type.Member` pairs below a message, because the bare `Identification` of an account,
  a security or a party is not a reference); and `Coexistence35to30TextFieldRule` of five types (`AlternatePartyIdentification2`, `SafekeepingPlaceTypeAndText2` and `3`,
  `GenericIdentification21`, `SecuritiesCertificate1`; the five `MarketIdentification` types name a path, `MarketIdentification/Description`, that the model does not have).
  `CoexistenceAmountRule` and `CoexistenceQuantityRule` on the 361 types that carry them (an amount is at most 15 characters, the decimal point included; the text does not say which
  fields, so every value of an amount type is checked, and for a quantity every number of any variant of a quantity choice, on the maintainer's ruling, issue #103; the length is
  that of the text the serializer writes: the invariant culture, the digits as given and a sign when there is one, no currency).
  The others (19) stay known issues until they are written the same way: the issuer and scheme names, the party proprietary identification, and the character set Z.
* **Interdependence across occurrences** ("one and only one BalanceType may be ELIG in all occurrences of HoldingBalance",
  "present in one or in all, not both"): measurable; wait for the reading.

## Derivative challenges

Rules that need something other than the message in front of the validator: another message of the same exchange (the original of a
status report, the payment a reversal reverses), the state of an account, or the date the message is processed. Not measurable by
a validator of one message. Known issue, silent; some can be offered as separate checks that take the other message.

## What changes against the validators that exist today

Replacing the hand-written validators with the complete ones changed what is accepted (each change is in the pull request of its
batch, with the tests of the old validators it corrected):

* **Refused now, was accepted:** the rules of the specification the old validators lacked (for example a `ChargesInformation` needs an
  `InstructedAmount`; an `IntermediaryAgent2` needs an `IntermediaryAgent1`; a collection that the specification requires at least
  once, such as `UnderlyingAcceptanceDetails` of a mandate report, now needs an item).
* **Accepted now, was refused:** an amount of zero (the specification has no such constraint), and what the old validators enforced
  from a guideline (an ultimate debtor that is the same as the debtor).

## Where each rule is kept

* `src/Validation/tools/generator/translations/` the readings of the prose rules, one file per distinct text.
* `<Type>Validator.Rules.cs` the rules written in C#, next to the validator.
* `report.json` of a generator run: `pending` lists the rules that are neither generated nor written.
* This file: why a rule is hard, and what we decided about it.

## Open decisions

1. How a warning is told from an error (`Severity.Warning` still makes `IsValid` false).
2. When a warning is raised (only when the rule's elements are present, not on every message).
3. Whether coexistence rules are opt-in (they are: off unless the application turns them on).
4. The ruling on each defect above, and which are reported to the maintainers of the standard.
