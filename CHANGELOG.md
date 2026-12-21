# Changelog

The versions of this package have three parts, `design.breaking.compatible`: the first changes with a redesign, the second with a change that breaks existing users, the third with every other change. Newest first. Each entry is written from the issues closed since the previous release.

## 1.1.1 (2026-12-21)

* Fixed: A condition over a collection holds when the collection is empty: ordinary payments are refused (#128).
* Changed: Publishing does not run the tests again when CI has already passed on the commit (#122).
* Changed: The release script measures from the alpha when the stable version exists (#123).
* Changed: A registry test fails on a busy runner: the first read is not started within five seconds (#125).

## 1.1.0 (2026-12-06)

* Breaking change: Validators accept null or default for required members of the interfaces (#17).
* Breaking change: A required member whose type is a code set is now enforced: an object that never set such a code is refused (#114).
* Breaking change: Rules that cannot be decided from the message, and guidelines, can now be judged by delegates of the validation context (#116).
* Breaking change: Requires Messages 1.1.0 and Primitives 1.2.0, where the numeric values of codes changed. Rebuild anything compiled against an earlier version (#118).
* Added: The package depends on the stable Primitives 1.1.1 and Messages 1.0.1, and the README says which messages are covered: 44 message definitions in pacs, pain and camt, with their components and choices (#15).
* Added: Complete every validator against the specification, and build the framework for the rest (#19).
* Added: Epic: validators for every business area of ISO 20022 (follow-on to #19) (#53).
* Added: Validators for area: head (#54).
* Added: Validators for area: admi (#55).
* Added: Validators for area: remt (#56).
* Added: Validators for area: trck (#57).
* Added: Validators for area: camt (#58).
* Added: Validators for area: nvlp, trea (#59).
* Added: Validators for area: catp, caam (#60).
* Added: Validators for area: canm, casr, cafm, cafr, cafc, caad (#61).
* Added: Validators for area: cain (#62).
* Added: Validators for area: casp, catm, caaa (#63).
* Added: Validators for area: colr (#64).
* Added: Validators for area: tsrv, secl (#65).
* Added: Validators for area: supl (#66).
* Added: Validators for area: tsin, tsmt (#67).
* Added: Validators for area: reda (#68).
* Added: Validators for area: fxtr (#69).
* Added: Validators for area: acmt (#70).
* Added: Validators for area: auth (#71).
* Added: Validators for area: setr (#72).
* Added: Validators for area: semt (#73).
* Added: Validators for area: sese (#74).
* Added: Validators for area: seev (#75).
* Added: Implement CoexistenceIdentificationRule (during the coexistence with ISO 15022) (#93).
* Added: Implement CoexistenceCharacterSetXRule (during the coexistence with ISO 15022) (#94).
* Added: Implement CoexistenceAmountRule and CoexistenceQuantityRule (during the coexistence with ISO 15022) (#103).
* Added: Update the state of the validation for each message (IsoValidationContext.UpdateContextForMessage) (#105).
* Added: Rulings on defects of the text: spellings, and what counts as the same occurrence (OccurrenceKey) (#107).
* Changed: Repoint the coverage scripts at the extracted repositories (#1).
* Changed: Tests: the minimal-sample test runs 7,000 interfaces one after another (most of a CI run) (#96).
* Changed: Count head, admi, remt and trck in the totals (their census pages were lost) (#97).
* Changed: State of the validation: one member for each rule with something to control, capability interfaces, Severity (#108).
* Changed: The rules that say the use of an element must be agreed: the caller says whether it was (#110).
* Changed: Validations of the caller's own, and state of the caller's own attached to a message (#111).
* Changed: Ask a validator what it enforces: DescribeRules(), and coverage pages whose counts are proved (#113).

## 1.1.0-alpha (2026-10-25)

* Breaking change: The package needs Primitives 1.1.0-alpha or later, whose types check what their standards say; its dependency ranges end before the first pre-release of the next second part (#10).
* Fixed: Four tests use a UTI that does not start with a valid LEI (#3).

## 1.0.0-alpha (2026-10-23)

* Added: The first version of the package.
