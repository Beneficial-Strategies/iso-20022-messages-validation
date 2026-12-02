// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Runtime.CompilerServices;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>Supplies the <see cref="IsoValidationContext"/> of a validation, and reads the one that applies to a rule.</summary>
public static class IsoValidationContextExtensions
{
    private const string RootKey = "BeneficialStrategies.Iso20022.Messages.Validation.IsoValidationContext";

    // One entry for each context of a validator that set its own scope. A context lives for one validation of one object, so nothing is shared
    // between validations, and the entry goes away with the context.
    private static readonly ConditionalWeakTable<IValidationContext, IsoValidationContext> Scopes = new();

    /// <summary>
    /// The state that applies to the rule being evaluated: the scope set by the nearest container being validated that set one, else the state the
    /// caller supplied for the call, else <see cref="IsoValidationContext.Default"/>.
    /// </summary>
    public static IsoValidationContext Iso(this IValidationContext context)
    {
        for (var c = context; c is not null; c = c.ParentContext)
        {
            if (Scopes.TryGetValue(c, out var scoped)) return scoped;
        }
        return context.RootContextData.TryGetValue(RootKey, out var root) && root is IsoValidationContext supplied ? supplied : IsoValidationContext.Default;
    }

    /// <summary>Supplies the state for the validation that <paramref name="context"/> starts: <c>validator.Validate(new ValidationContext&lt;T&gt;(x).UseIsoContext(iso))</c>.</summary>
    public static ValidationContext<T> UseIsoContext<T>(this ValidationContext<T> context, IsoValidationContext iso)
    {
        context.RootContextData[RootKey] = iso ?? throw new ArgumentNullException(nameof(iso));
        return context;
    }

    /// <summary>Supplies <paramref name="iso"/> as the state of the call unless the caller already supplied one: what the caller sets for a call wins over the container's.</summary>
    internal static void SeedIsoContext(this IValidationContext context, IsoValidationContext iso)
    {
        if (!context.RootContextData.ContainsKey(RootKey)) context.RootContextData[RootKey] = iso;
    }

    /// <summary>
    /// For a validator to call in <c>PreValidate</c>: sets the state of its own object and everything below it to <paramref name="derive"/> applied to
    /// the state that applied above. The change lasts for this validation of this object only.
    /// </summary>
    public static void SetIsoScope(this IValidationContext context, Func<IsoValidationContext, IsoValidationContext> derive)
    {
        var derived = derive(context.Iso());
        Scopes.Remove(context);
        Scopes.Add(context, derived);
    }

    /// <summary>
    /// Applies <see cref="IsoValidationContext.UpdateContextForMessage"/> to the message being validated: the state it returns is the one the validation of this message (and of
    /// everything below it) reads. The validator of every message calls it first, from <c>PreValidate</c>; a validator that an application writes for a message of its own calls it
    /// the same way. It does nothing when the instance is not a message.
    /// </summary>
    /// <typeparam name="T">The type of the object being validated.</typeparam>
    /// <param name="context">The context of the validation.</param>
    public static void ApplyMessageContext<T>(this ValidationContext<T> context)
    {
        if (context.InstanceToValidate is not IOuterRecord message) return;
        context.SetIsoScope(iso => iso.UpdateContextForMessage(iso, message) ?? iso);
        foreach (var validator in context.Iso().CustomValidations)
        {
            if (!validator.CanValidateInstancesOfType(message.GetType())) continue;
            // the validator gets the message and the root data of this validation (the state among it); its failures are the failures of this validation
            var custom = new ValidationContext<object>(message);
            foreach (var entry in context.RootContextData) custom.RootContextData[entry.Key] = entry.Value;
            custom.RootContextData[RootKey] = context.Iso();   // the state this message was given by the updater, not the one the caller started with
            foreach (var failure in validator.Validate(custom).Errors) context.AddFailure(failure);
        }
    }

    /// <summary>
    /// Validates <paramref name="child"/> with <paramref name="validator"/> as a child of the validation in progress, as a rule's own
    /// <c>SetValidator</c> does: the rules of the child read the same <see cref="IsoValidationContext"/> and see the same containers
    /// (<c>ParentContext</c>), and <b>the failures of the child become failures of the validation in progress</b>. A rule written by hand that validates
    /// another object and reports what is wrong with it must use this, and not <c>validator.Validate(child)</c>, which starts a new validation that knows
    /// nothing of the state and silently applies the default.
    /// </summary>
    /// <param name="context">The context of the rule that is running.</param>
    /// <param name="validator">The validator of the child.</param>
    /// <param name="child">The object to validate.</param>
    /// <returns>The failures of the validation in progress, the child's included, to look at; do not add them again.</returns>
    public static ValidationResult ValidateChild<TParent, TChild>(this ValidationContext<TParent> context, IValidator<TChild> validator, TChild child) =>
        validator.Validate(context.CloneForChildValidator(child, preserveParentContext: true));

    /// <summary>The asynchronous form of <see cref="ValidateChild{TParent, TChild}"/>.</summary>
    public static Task<ValidationResult> ValidateChildAsync<TParent, TChild>(
        this ValidationContext<TParent> context,
        IValidator<TChild> validator,
        TChild child,
        CancellationToken cancellation = default) =>
        validator.ValidateAsync(context.CloneForChildValidator(child, preserveParentContext: true), cancellation);

    /// <summary>
    /// Validates <paramref name="child"/> on its own, with the state that applies to the rule that is running, and returns its result without
    /// adding anything to the validation in progress. For a rule that uses whether the child is valid as a condition and reports something of its own.
    /// The rules of the child read the state, but the containers above the rule are not visible to them.
    /// </summary>
    /// <param name="context">The context of the rule that is running.</param>
    /// <param name="validator">The validator of the child.</param>
    /// <param name="child">The object to validate.</param>
    /// <returns>The result of the child alone.</returns>
    public static ValidationResult ValidateChildSeparately<TParent, TChild>(this ValidationContext<TParent> context, IValidator<TChild> validator, TChild child)
    {
        var separate = new ValidationContext<TChild>(child);
        foreach (var entry in context.RootContextData) separate.RootContextData[entry.Key] = entry.Value;
        separate.RootContextData[RootKey] = ((IValidationContext)context).Iso();
        return validator.Validate(separate);
    }
}
