// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using FluentValidation.TestHelper;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// Validates with a state of your choice, to test the rules that read the <see cref="IsoValidationContext"/>: one line for each case, with no
/// <c>ValidationContext</c> to build. They are for tests, but nothing in them is specific to a test framework.
/// </summary>
/// <example>
/// <code>
/// var result = sut.ValidateWith(party, iso =&gt; iso.WithCoexistence(true));
/// sut.TestValidateWith(party, iso =&gt; iso.WithProcessingDate(new DateTime(2026, 1, 31))).ShouldHaveValidationErrorFor(x =&gt; x.Date);
/// </code>
/// </example>
public static class IsoValidationContextTesting
{
    /// <summary>Validates <paramref name="instance"/> with the state <paramref name="iso"/>.</summary>
    public static ValidationResult ValidateWith<T>(this IValidator<T> validator, T instance, IsoValidationContext iso) =>
        validator.Validate(new ValidationContext<T>(instance).UseIsoContext(iso));

    /// <summary>Validates <paramref name="instance"/> with the state that <paramref name="configure"/> makes from <see cref="IsoValidationContext.Default"/>.</summary>
    public static ValidationResult ValidateWith<T>(this IValidator<T> validator, T instance, Func<IsoValidationContext, IsoValidationContext> configure) =>
        validator.ValidateWith(instance, configure(IsoValidationContext.Default));

    /// <summary>The asynchronous form of <see cref="ValidateWith{T}(IValidator{T}, T, IsoValidationContext)"/>.</summary>
    public static Task<ValidationResult> ValidateWithAsync<T>(this IValidator<T> validator, T instance, IsoValidationContext iso, CancellationToken cancellation = default) =>
        validator.ValidateAsync(new ValidationContext<T>(instance).UseIsoContext(iso), cancellation);

    /// <summary>Validates for a test (<c>ShouldHaveValidationErrorFor</c> and the others of FluentValidation.TestHelper) with the state <paramref name="iso"/>.</summary>
    public static TestValidationResult<T> TestValidateWith<T>(this IValidator<T> validator, T instance, IsoValidationContext iso) =>
        validator.TestValidate(new ValidationContext<T>(instance).UseIsoContext(iso));

    /// <summary>Validates for a test with the state that <paramref name="configure"/> makes from <see cref="IsoValidationContext.Default"/>.</summary>
    public static TestValidationResult<T> TestValidateWith<T>(this IValidator<T> validator, T instance, Func<IsoValidationContext, IsoValidationContext> configure) =>
        validator.TestValidateWith(instance, configure(IsoValidationContext.Default));
}
