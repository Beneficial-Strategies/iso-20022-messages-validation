# Customizing the validation

The specification cannot know your agreements, your counterparties or your own requirements. This package does not guess them: **the state of a validation, `IsoValidationContext`, is where
you tell it**, once at startup and again for each message, and the rules and your own validations read it. This document shows what can be customized and how to set it up with dependency
injection. Every example of the worked part is compiled and run by `tests/Validation.Tests/Context/CustomizationExampleTests.cs`.

## What you can customize

| You want to | You use | Where it is told |
|---|---|---|
| Know whether a rule that depends on an agreement applies ("the use must be pre-agreed") | `iso.WithBilateralAgreements(...)` and `iso.WithAgreement(use => errors)`, or the member of one rule | `docs/Validators.md`, issue #110 |
| Judge what the supplementary data of a message holds ("must not be used for information about a transaction") | `iso.WithSupplementaryDataCheck(block => errors)`, or the member of one rule | `docs/Validators.md` |
| Judge any rule the message cannot decide (a meaning, another message, a role), or a guideline | `iso.WithRuleJudgement(candidate => errors)` and `iso.WithGuidelineCheck(candidate => violations)`, or the members `JudgeRule` and `CheckGuideline` of one rule: they are given the object being examined, the object that holds it, the rule and its text | `docs/Validators.md` |
| Turn a rule off, or make its failures warnings | `iso.SetAllSeverity(...)`, or `iso with { SomeRule = new RuleSettings { Severity = RuleSeverity.Warning } }` | `docs/Validators.md` |
| Say whether the coexistence with ISO 15022 is in force | `iso.WithCoexistence(true)` | `docs/Validators.md` |
| Say what counts as "the same occurrence" or "the same value" | `iso.WithOccurrenceKey(item => ...)` | `docs/Validators.md` |
| Say which values found in a free text are reported | `iso.WithMisplacedValueFilter(match => ...)` | `docs/Validators.md` |
| **Add requirements of your own** ("the value specified for XyzIdentifier has expired") | `iso.WithCustomValidations(validator, ...)` | here |
| **Attach state of your own** to a message, and branch on it | `iso.SetCustomProperty("name", value)`, read with `GetCustomProperty<T>("name")` | here |
| **Change any of it for one counterparty** | `iso.WithMessageUpdater((state, message) => ...)` | here |

## How the state flows

1. **At startup** you build the state every validation starts from (`ConfigureIsoValidationContext`). It is made once, when the container is first asked for it.
2. **For each message**, the validator of the message calls your updaters, in the order they were added, each with the state the one before returned and the message. Whatever they return is the
   state **of that message only**: the state is immutable (every `With...` returns a copy), so a counterparty's settings cannot leak into the next message, even when many are validated at once.
3. **The rules** of the message read their own settings from that state; **your custom validations** run on the message and read the same state (`ctx.Iso()`).

## A worked example

The company receives `pain.001.001.13` from counterparties. It keeps a directory of them: when a counterparty's certificate expires, how many payment instructions it may send in a message, and which
of the elements "that must be agreed" it did agree. The first two are requirements of the company, not of ISO 20022, and are written as validators of FluentValidation; the third is the
agreement the rules ask about.

### What the company knows

A record, because it is immutable as the state is; and a directory that the company implements as it likes (a database, a cache of one: the updater is synchronous, so cache it).

```C#
public sealed record Partner(string Name, DateOnly CertificateExpires, int MaxInstructions, IReadOnlySet<string> AgreedElements);

public interface IPartnerDirectory
{
    Partner? Find(string sender);
}
```

### The requirements of your own

Any `AbstractValidator<T>` of a message. It reads what the updater attached; the validator is made by the container, so it can have what it needs injected (here the clock, which makes it testable).
A failure has the code, the message and the property you give it: the caller sees exactly your words.

```C#
public sealed class PartnerCertificateIsCurrent : AbstractValidator<ICustomerCreditTransferInitiationV13>
{
    public PartnerCertificateIsCurrent(TimeProvider clock)
    {
        RuleFor(x => x.GroupHeader.MessageIdentification).Custom((_, ctx) =>
        {
            if (ctx.Iso().GetCustomProperty<Partner>("partner") is { } partner && partner.CertificateExpires < DateOnly.FromDateTime(clock.GetUtcNow().Date))
                ctx.AddFailure(new ValidationFailure("GroupHeader.MessageIdentification", $"The certificate of {partner.Name} expired on {partner.CertificateExpires:yyyy-MM-dd}.") { ErrorCode = "PartnerCertificateExpired" });
        });
    }
}

public sealed class PartnerSendsNoMoreThanItMay : AbstractValidator<ICustomerCreditTransferInitiationV13>
{
    public PartnerSendsNoMoreThanItMay()
    {
        RuleFor(x => x.PaymentInformation).Custom((instructions, ctx) =>
        {
            var count = instructions.Count();
            if (ctx.Iso().GetCustomProperty<Partner>("partner") is { } partner && count > partner.MaxInstructions)
                ctx.AddFailure(new ValidationFailure("PaymentInformation", $"{partner.Name} may send {partner.MaxInstructions} payment instructions in a message, and sent {count}.") { ErrorCode = "PartnerInstructionLimit" });
        });
    }
}
```

### Startup

```C#
var services = new ServiceCollection();
services.AddSingleton<IPartnerDirectory, Directory>();         // yours
services.AddSingleton<TimeProvider>(TimeProvider.System);
services.AddSingleton<PartnerCertificateIsCurrent>();
services.AddSingleton<PartnerSendsNoMoreThanItMay>();

services.AddIso20022MessageValidators(["pain.001.001.13"]);    // you name the versions

services.ConfigureIsoValidationContext((provider, iso) =>
{
    var partners = provider.GetRequiredService<IPartnerDirectory>();
    return iso
        .WithCustomValidations(provider.GetRequiredService<PartnerCertificateIsCurrent>(), provider.GetRequiredService<PartnerSendsNoMoreThanItMay>())
        .WithMessageUpdater((state, message) =>
        {
            // the convention of this company: the identification of a message starts with the code of the sender
            var sender = ((ICustomerCreditTransferInitiationV13)message).GroupHeader.MessageIdentification.ToString()![..4];
            return partners.Find(sender) is { } partner
                ? state.SetCustomProperty("partner", partner).WithAgreement(use => partner.AgreedElements.Contains(use.Element) ? [] : [$"{use.Element} is not agreed with {partner.Name}"])
                : state;
        });
});
```

* The overload with the `provider` lets the configuration use the container (the directory, the validators). The one without it, `ConfigureIsoValidationContext(iso => ...)`, is for what needs none.
* The state is a **singleton**, made when first asked: capture singletons (here the directory and the clock). A scoped service captured in it would live as long as the container.
* A validator of your own is registered like any service; if it has no dependencies, `new PartnerSendsNoMoreThanItMay()` is as good.
* `ConfigureIsoValidationContext` can be called several times, in several places of the startup; the changes apply in the order of the calls.

### Using it

```C#
var validator = provider.GetRequiredService<IValidator<ICustomerCreditTransferInitiationV13>>();
var result = validator.Validate(message);
// result.Errors holds the failures of the specification's rules and of your validations alike; yours have your ErrorCode:
//   PartnerCertificateExpired   GroupHeader.MessageIdentification   The certificate of ACME expired on 2026-06-30.
//   PartnerInstructionLimit     PaymentInformation                  ACME may send 0 payment instructions in a message, and sent 1.
```

What the updater did is only for this message. The next one, from a counterparty the directory does not know, gets the state the container made, with no `partner` property, so your validations find nothing to
branch on and say nothing.

## Other things the updater does well

An updater returns a copy with whatever differs for that counterparty. The same hook, for what the rules need:

```C#
iso.WithMessageUpdater((state, message) => Sender(message) switch
{
    "OLD1" => state.WithCoexistence(true),                                          // a partner still on ISO 15022 formats
    "TEST" => state.SetAllSeverity(RuleSeverity.Warning),                           // a test partner: report everything, refuse nothing
    "ACME" => state with { AdditionalInformationRule = new MisplacedValueRuleSettings { Severity = RuleSeverity.None } },   // one rule, off
    _ => state,
})
```

## What your validations may and may not do

* They run **once per message, on the message** (the root), and only if they can validate its type: a validator of `ICustomerCreditTransferInitiationV13` is not run for a camt message, a validator of
  `IOuterRecord` runs for every message. They walk down to the element they care about themselves.
* Their failures **come first** in the list, before those of the specification's rules. They are the failures of the validation: as with any failure of FluentValidation, `IsValid` is false when there is one, whatever its `Severity`; give a failure `Severity = Severity.Warning` and the caller tells warnings from errors by it.
* They must be **synchronous** (no `MustAsync`) and safe to run for several messages at the same time: they are shared, not made for each call.
* They see the state of **their message**: what the updater returned, not the state the container made. Read it with `ctx.Iso()`; read your own properties with `GetCustomProperty<T>`.
* `GetCustomProperty<T>` returns `default` for a property that was not set or is not a `T`; `TryGetCustomProperty<T>` tells absent from default (a value type's `0`).
* A property is a value of your own type. Make it an immutable record: the state is shared by whatever reads it at the same time.

## A state of your own

When a property by name is not enough, derive from the record (it is not sealed, and stays that way) and register it yourself; the conveniences keep your type through `with`.

```C#
public sealed record CompanyState : IsoValidationContext { public Partner? Current { get; init; } }

services.AddSingleton<IsoValidationContext>(new CompanyState());    // replaces what ConfigureIsoValidationContext made
```

Prefer properties by name for a handful of values, and your own record when the rules you write by hand read many.

## Testing

* A state for one test: `IsoValidationContext.Default.WithCustomValidations(new MyValidator()).SetCustomProperty("partner", new Partner(...))`, given to the validator with
  `validator.ValidateWith(message, state)`. No container is needed.
* To test the updater, call `state.UpdateContextForMessage(state, message)` and look at what it returned.
* To test the whole startup, build the `ServiceProvider` as above with a fake directory and a fake `TimeProvider`, as the tests of this document do.
