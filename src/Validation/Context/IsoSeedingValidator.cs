// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// The validator of a message, as the container hands it out: it starts every validation with the <see cref="IsoValidationContext"/> that is
/// registered in the container, unless the caller supplied one for the call (<see cref="IsoValidationContextExtensions.UseIsoContext{T}"/>).
/// Everything else is the validator it wraps.
/// </summary>
internal sealed class IsoSeedingValidator<T> : IValidator<T>
{
    private readonly IValidator<T> _inner;
    private readonly IsoValidationContext _iso;

    public IsoSeedingValidator(IValidator<T> inner, IsoValidationContext iso)
    {
        _inner = inner;
        _iso = iso;
    }

    public ValidationResult Validate(T instance) => _inner.Validate(Seed(new ValidationContext<T>(instance)));

    public Task<ValidationResult> ValidateAsync(T instance, CancellationToken cancellation = default) =>
        _inner.ValidateAsync(Seed(new ValidationContext<T>(instance)), cancellation);

    public ValidationResult Validate(IValidationContext context) => _inner.Validate(Seed(context));

    public Task<ValidationResult> ValidateAsync(IValidationContext context, CancellationToken cancellation = default) =>
        _inner.ValidateAsync(Seed(context), cancellation);

    public IValidatorDescriptor CreateDescriptor() => _inner.CreateDescriptor();

    public bool CanValidateInstancesOfType(Type type) => _inner.CanValidateInstancesOfType(type);

    private TContext Seed<TContext>(TContext context)
        where TContext : IValidationContext
    {
        context.SeedIsoContext(_iso);
        return context;
    }
}

/// <summary>Makes the <see cref="IsoSeedingValidator{T}"/> of a validator whose type is known only at run time.</summary>
internal static class IsoSeedingValidator
{
    /// <summary>Wraps <paramref name="inner"/> (a validator of <paramref name="validatedType"/>) so that it starts from <paramref name="iso"/>.</summary>
    internal static IValidator Wrap(Type validatedType, IValidator inner, IsoValidationContext iso) =>
        (IValidator)Activator.CreateInstance(
            typeof(IsoSeedingValidator<>).MakeGenericType(validatedType),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            binder: null,
            args: [inner, iso],
            culture: null)!;
}
