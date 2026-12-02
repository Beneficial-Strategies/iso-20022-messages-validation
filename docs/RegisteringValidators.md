# Registering validators with dependency injection

Constructing one validator with `new` is fine for a quick check, but every validator in this package composes its children via
constructor injection: the two-constructor pattern you'll see throughout the source (a DI constructor taking `IValidator<T>` for each
child, and a parameterless convenience constructor for exactly the kind of one-off use above). The `AddIso20022...` methods register them
with a standard `IServiceCollection`.

The examples below construct a `ServiceCollection` directly, which needs one more package in a plain console app (ASP.NET Core and other
hosts already bring this in for you):

```bash
dotnet add package Microsoft.Extensions.DependencyInjection --version 8.0.0
```

## You name the versions of the messages

Business requirements say which version of each message a system accepts, and a message can have many (`CustomerCreditTransferInitiationV03`
to `V13`). **A message validator is registered only when you name it.** Nothing registers a message you did not ask for, and a version that
a later snapshot adds is never loaded or substituted for the one you named. Upgrading the package does not change which versions you
validate; you change that line yourself.

### By the identifier of the message

The identifiers are the ones in the specification and in your requirements:

```C#
using BeneficialStrategies.Iso20022.Messages.Validation;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddIso20022MessageValidators(["pain.001.001.12", "pain.001.001.13"]);
using var provider = services.BuildServiceProvider();

var validator = provider.GetRequiredService<IValidator<ICustomerCreditTransferInitiationV13>>();
```

As a parameter list, when the names come from a request or a configuration:

```C#
services.AddIso20022MessageValidators("pain.002.001.11", "pain.002.001.12");
```

Each named message is registered with everything it needs (every component, choice and code set underneath it), and nothing else:
`ICustomerCreditTransferInitiationV11` is not resolvable here, nor is any other message. An identifier that no validator in the package
has throws an `ArgumentException` naming it, and registers nothing.

### By the type of the message

The same, with the interface types, when you have them at hand:

```C#
services.AddIso20022Validators(
    rootTypes: [typeof(ICustomerCreditTransferInitiationV12), typeof(ICustomerCreditTransferInitiationV13)]
);
```

As a parameter list:

```C#
services.AddIso20022Validators(typeof(ICustomerPaymentStatusReportV11), typeof(ICustomerPaymentStatusReportV12));
```

`rootTypes` (and the parameter list) computes the dependency closure of each type by walking the validators' own dependency-injection constructors, so it registers
precisely what the given messages need. A type with no validator in the package throws an `ArgumentException`.

## Everything that is not a message

```C#
services.AddIso20022Validators();
```

registers every **component, choice and code set** validator and the default external code registry, and **no message validator**. Use it
when you validate a component on its own (an address, a party), or to have the shared validators available while you name messages
separately. With a predicate, the predicate alone decides, and can name message validators:

```C#
// A raw predicate over each concrete validator type, for anything the above do not cover.
services.AddIso20022Validators(filter: validatorType => validatorType.Namespace!.EndsWith(".pain"));
```

Filtering out a validator that another registered validator depends on makes resolution of the dependent one throw at first use, not at
registration; prefer the identifier or `rootTypes` forms, which cannot do that.

## The state of the validation

The rules that depend on something outside the message (whether the period of coexistence with ISO 15022 is in force, which misplaced values are reported) read a
record, `IsoValidationContext`, that the container hands out. It is registered when you name messages, and the default applies unless you change it:

```C#
services.ConfigureIsoValidationContext(iso => iso.WithCoexistence(true));      // every validation starts from this
services.AddIso20022MessageValidators(["pain.001.001.13"]);
```

* `ConfigureIsoValidationContext` can be called any number of times, before or after the validators are registered; the changes apply in the order of the calls.
* To use a state of your own (a record derived from `IsoValidationContext`), register it yourself: `services.AddSingleton<IsoValidationContext>(new CompanyState())`. The last one
  registered is the one the container hands out, and it replaces what `ConfigureIsoValidationContext` made.
* A caller can supply another state for one call, which wins over the registered one: `validator.Validate(new ValidationContext<T>(message).UseIsoContext(iso))`.
* **What depends on the sender and the receiver** is set the same way, with `iso.WithMessageUpdater((state, message) => ...)`: it runs at the start of each message, can look the
  agreements of this counterparty up (cache them: it is synchronous), and returns the state that message is validated with. Several can be added; they run in the order of the calls
  (`docs/Validators.md`).
* The message validators you name start from the registered state. The validators registered by `AddIso20022Validators()` (the components, on their own) do not:
  validate a component with the state of the call, or the default.

How a rule reads the state and how to test with different values is in `docs/Validators.md`; adding validations of your own and attaching state to a message, with a complete startup, is in `docs/CustomizingValidation.md`. `ConfigureIsoValidationContext((provider, iso) => ...)` also hands you the container, for a configuration that needs its services.

## Migrating from a business-area registration

`AddIso20022Validators(businessAreas: ["pain"])` is no longer supported (calling it is a compile error, and a caller built against an older
version gets a `NotSupportedException`): an area names no version, and registering every message of it would load versions a later
snapshot adds. Replace it with the messages you validate:

```C#
// before
services.AddIso20022Validators(businessAreas: ["pain"]);
// after: the versions your requirements name
services.AddIso20022MessageValidators(["pain.001.001.13", "pain.002.001.15"]);
```

The same applies to a call that relied on `AddIso20022Validators()` registering every message: it now registers none, so add the
`AddIso20022MessageValidators` call that names them.

## External code sets

Every form above registers the default external code registry. See [ExternalCodeSets.md](ExternalCodeSets.md) to override one code set or
to check against the live lists.
