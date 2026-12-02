// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.seev;
using FluentValidation;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// <c>IsoValidationContext.CustomValidations</c>: validators of the application, with requirements that are peculiar to it, run for each message, and their failures are the failures of the
/// validation, as the validator gives them.
/// </summary>
public class CustomValidationsTests(Xunit.Abstractions.ITestOutputHelper output)
{
    private sealed class IdentifierHasExpired : AbstractValidator<ICorporateActionCancellationAdviceV01>
    {
        public IdentifierHasExpired() =>
            RuleFor(x => x.Identification).Must(_ => false).WithErrorCode("Expired").WithMessage("The value specified for the identification has expired.").WithSeverity(Severity.Warning);
    }

    private sealed class ForAnotherMessage : AbstractValidator<ICorporateActionNotificationV10>
    {
        public ForAnotherMessage() => RuleFor(x => x).Must(_ => false).WithMessage("not for this message");
    }

    private static FluentValidation.Results.ValidationResult Validate(IsoValidationContext state) =>
        new CorporateActionCancellationAdviceV01Validator().ValidateWith(IsoSample.Minimal<ICorporateActionCancellationAdviceV01>(), state);

    [Fact]
    public void ByDefault_ThereAreNone_AndTheSampleIsValid()
    {
        Assert.Empty(IsoValidationContext.Default.CustomValidations);
        Assert.Empty(Validate(IsoValidationContext.Default).Errors);
    }

    [Fact]
    public void ACustomValidation_ReportsInItsOwnWords_CodeAndSeverity()
    {
        var failure = Assert.Single(Validate(IsoValidationContext.Default.WithCustomValidations(new IdentifierHasExpired())).Errors);
        output.WriteLine(failure.PropertyName + " | " + failure.ErrorCode + " | " + failure.ErrorMessage);

        Assert.Equal("Expired", failure.ErrorCode);
        Assert.Equal("The value specified for the identification has expired.", failure.ErrorMessage);
        Assert.Equal(Severity.Warning, failure.Severity);
        Assert.Equal("Identification", failure.PropertyName);
    }

    [Fact]
    public void AValidatorOfAnotherMessage_IsNotRun() =>
        Assert.Empty(Validate(IsoValidationContext.Default.WithCustomValidations(new ForAnotherMessage())).Errors);

    [Fact]
    public void ValidationsAreAddedInOrder_AndAddingDoesNotChangeTheContextItCameFrom()
    {
        var one = IsoValidationContext.Default.WithCustomValidations(new IdentifierHasExpired());
        var two = one.WithCustomValidations(new IdentifierHasExpired());

        Assert.Single(one.CustomValidations);
        Assert.Equal(2, two.CustomValidations.Count());
        Assert.Equal(2, Validate(two).Errors.Count);
    }

    [Fact]
    public void TheUpdaterOfTheMessage_CanAddThemForOneCounterpartyOnly()
    {
        var state = IsoValidationContext.Default.WithMessageUpdater((iso, message) => message is ICorporateActionCancellationAdviceV01 m && m.Identification.Identification.ToString() == "NOBODY" ? iso.WithCustomValidations(new IdentifierHasExpired()) : iso);

        Assert.Empty(Validate(state).Errors);   // the sample is from someone else
        Assert.Empty(state.CustomValidations);  // and the state itself was not changed
    }

    [Fact]
    public void TheCustomValidationsAreAnInterfaceOfTheirOwn()
    {
        Assert.True(typeof(ICustomValidationsChangesRuleBehavior).IsAssignableFrom(typeof(IsoValidationContext)));
        Assert.IsAssignableFrom<ICustomValidationsChangesRuleBehavior>(IsoValidationContext.Default);
    }

    // ── custom properties: the updater attaches state of its own, the custom validations branch on it ──
    private sealed record Partner(string Name, bool CertificateExpired);

    private sealed class CertificateIsCurrent : AbstractValidator<ICorporateActionCancellationAdviceV01>
    {
        public CertificateIsCurrent() =>
            RuleFor(x => x).Custom((_, ctx) =>
            {
                if (ctx.Iso().GetCustomProperty<Partner>("partner") is { CertificateExpired: true } partner)
                    ctx.AddFailure("Identification", "The certificate of " + partner.Name + " has expired.");
            });
    }

    private static IsoValidationContext Looked(bool expired) =>
        IsoValidationContext.Default
            .WithMessageUpdater((iso, _) => iso.SetCustomProperty("partner", new Partner("ACME", expired)))
            .WithCustomValidations(new CertificateIsCurrent());

    [Fact]
    public void TheUpdaterAttachesState_AndTheCustomValidationBranchesOnIt()
    {
        var failure = Assert.Single(Validate(Looked(expired: true)).Errors);
        output.WriteLine(failure.PropertyName + " | " + failure.ErrorMessage);

        Assert.Equal("The certificate of ACME has expired.", failure.ErrorMessage);
        Assert.Empty(Validate(Looked(expired: false)).Errors);
    }

    [Fact]
    public void ASetPropertyIsACopy_TheStateItCameFromIsNotChanged()
    {
        var before = IsoValidationContext.Default;
        var after = before.SetCustomProperty("n", 5).SetCustomProperty("n", 6).SetCustomProperty("s", "x");

        Assert.Empty(before.CustomProperties);
        Assert.Equal(6, after.GetCustomProperty<int>("n"));
        Assert.Equal("x", after.GetCustomProperty<string>("s"));
    }

    [Fact]
    public void AnAbsentProperty_OrOneOfAnotherType_IsDefault_AndTryTellsAbsentFromDefault()
    {
        var iso = IsoValidationContext.Default.SetCustomProperty("zero", 0);

        Assert.Null(iso.GetCustomProperty<string>("missing"));
        Assert.Null(iso.GetCustomProperty<string>("zero"));   // an int, not a string
        Assert.False(iso.TryGetCustomProperty<int>("missing", out _));
        Assert.True(iso.TryGetCustomProperty<int>("zero", out var zero));
        Assert.Equal(0, zero);
    }

    [Fact]
    public void ThePropertiesOfOneMessage_AreNotSeenByTheNext()
    {
        var state = IsoValidationContext.Default
            .WithMessageUpdater((iso, message) => iso.SetCustomProperty("partner", new Partner("ACME", CertificateExpired: message.GetHashCode() % 2 == 0)))
            .WithCustomValidations(new CertificateIsCurrent());
        Assert.Empty(state.CustomProperties);   // nothing was set on the state the caller holds
        _ = Validate(state);
        Assert.Empty(state.CustomProperties);
    }

    [Fact]
    public void TheyAreAnInterfaceOfTheirOwn_AndANameIsRequired()
    {
        Assert.IsAssignableFrom<ICustomPropertiesChangesRuleBehavior>(IsoValidationContext.Default);
        Assert.Throws<ArgumentException>(() => IsoValidationContext.Default.SetCustomProperty("", 1));
    }
}
