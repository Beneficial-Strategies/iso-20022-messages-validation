// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using FluentValidation;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// Implemented by the state of a validation that lets the application add validations of its own, with the requirements that are peculiar to it and are not in the specification
/// ("the value specified for XyzIdentifier has expired", "this counterparty does not accept more than three payment instructions"). They are written as any validator of FluentValidation is.
/// </summary>
public interface ICustomValidationsChangesRuleBehavior
{
    /// <summary>
    /// The validators the application adds. Each is run once for each message, on the message (the root of the validation, which is where the validators of messages run), and
    /// only if it can validate the message's type: a validator of <c>IPacs00800114</c> is not run for a camt message, and a validator of <c>IOuterRecord</c> is run for every message. Its failures are
    /// the failures of the validation, with the codes, messages and severities the validator gives them; they name properties from the message down, as the failures of the rules do.
    /// The default is none. A validator must be synchronous (no <c>MustAsync</c>), as the rules of the package are, and safe to run for several messages at the same time. The list is part of
    /// the state, so the updater of the message (<see cref="IsoValidationContext.UpdateContextForMessage"/>) can add the validators of one counterparty for that counterparty's messages only.
    /// </summary>
    IEnumerable<IValidator> CustomValidations { get; init; }
}

/// <summary>
/// Implemented by the state of a validation that lets the application attach state of its own to it, by name, in the updater of the message
/// (<see cref="IsoValidationContext.UpdateContextForMessage"/>), and read it back in its custom validations (<see cref="ICustomValidationsChangesRuleBehavior"/>) or in a rule it writes by hand
/// (<c>ctx.Iso().GetCustomProperty&lt;CompanyState&gt;("company")</c>).
/// </summary>
public interface ICustomPropertiesChangesRuleBehavior
{
    /// <summary>The properties set so far, by name. The state is immutable, so this is never changed: <see cref="IsoValidationContext.SetCustomProperty{T}"/> makes a copy.</summary>
    IReadOnlyDictionary<string, object?> CustomProperties { get; init; }

    /// <summary>The property of this name, if one was set and its value is a <typeparamref name="T"/>; otherwise <see langword="default"/>. <see cref="TryGetCustomProperty{T}"/> tells absent from default.</summary>
    T? GetCustomProperty<T>(string name);

    /// <summary>Whether a property of this name was set and its value is a <typeparamref name="T"/>, and the value.</summary>
    bool TryGetCustomProperty<T>(string name, out T? value);
}
