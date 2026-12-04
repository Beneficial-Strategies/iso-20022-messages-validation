// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.Messages.Validation.Components;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// The rules that say the use of an element "must be pre-agreed" between the parties. Whether anything was agreed is not in the message, so the caller tells: by default every use is agreed
/// and the rule never fails; a caller that knows there is no agreement gets a failure that names the element.
/// </summary>
public class AgreementTests(Xunit.Abstractions.ITestOutputHelper output)
{
    // RequestDetails1 has OtherProcessing (a collection) next to elements that are not in use.
    private static IRequestDetails1 Used() =>
        IsoDataFactory.With(IsoSample.Minimal<IRequestDetails1>(), b => b.Set(x => x.OtherProcessing).To([IsoSample.Minimal<IGenericIdentification20>()]));

    private static List<FluentValidation.Results.ValidationFailure> Failures(IRequestDetails1 message, IsoValidationContext state) =>
        new RequestDetails1Validator().ValidateWith(message, state).Errors.Where(e => e.ErrorCode == "OtherProcessingRule").ToList();

    [Fact]
    public void ByDefault_EveryUseIsAgreed_AndTheRuleNeverFails() => Assert.Empty(Failures(Used(), IsoValidationContext.Default));

    [Fact]
    public void WhereTheCallerSaysThereIsNoAgreement_TheUseIsAFailure_NamingTheElement()
    {
        var failure = Assert.Single(Failures(Used(), IsoValidationContext.Default.WithAgreement(_ => ["not agreed"])));
        output.WriteLine(failure.PropertyName + " | " + failure.ErrorMessage);

        Assert.Equal("OtherProcessing", failure.PropertyName);
        Assert.Contains("not agreed", failure.ErrorMessage);
    }

    [Fact]
    public void AnElementThatIsNotInUse_NeedsNoAgreement() =>
        Assert.Empty(Failures(IsoDataFactory.With(Used(), b => b.Set(x => x.OtherProcessing).To([])), IsoValidationContext.Default.WithAgreement(_ => ["not agreed"])));

    [Fact]
    public void TheCallerIsAskedWithTheRule_TheType_AndTheElement()
    {
        var asked = new List<AgreementCandidate>();
        _ = Failures(Used(), IsoValidationContext.Default.WithAgreement(c => { asked.Add(c); return []; }));

        var candidate = Assert.Single(asked);
        Assert.Equal("OtherProcessingRule", candidate.Rule);
        Assert.Equal("OtherProcessing", candidate.Element);
        Assert.Equal("RequestDetails1", candidate.Type);
    }

    [Fact]
    public void ARuleCanBeChangedOnItsOwn_WithoutTheOthers()
    {
        var state = IsoValidationContext.Default with { OtherProcessingRule = new AgreementRuleSettings { CheckAgreement = _ => ["not agreed"], Severity = RuleSeverity.Warning } };
        var failure = Assert.Single(Failures(Used(), state));

        Assert.Equal(FluentValidation.Severity.Warning, failure.Severity);
        Assert.Equal(RuleSeverity.Error, IsoValidationContext.Default.InvestorCapacityRule.Severity);
    }

    [Fact]
    public void WhereBilateralAgreementsAreNotEnabled_AnyUseIsAFailure_AndTheCallerIsNotAsked()
    {
        var asked = 0;
        var state = IsoValidationContext.Default.WithAgreement(_ => { asked++; return []; }).WithBilateralAgreements(false);

        var failure = Assert.Single(Failures(Used(), state));

        Assert.Equal("OtherProcessing", failure.PropertyName);
        Assert.Contains("Data not allowed when bilateral agreements not enabled", failure.ErrorMessage);
        Assert.Equal(0, asked);
    }

    [Fact]
    public void WhereBilateralAgreementsAreEnabled_TheCallerChecksWhatTheMessageProvides_AgainstTheAgreement()
    {
        var seen = new List<object?>();
        _ = Failures(Used(), IsoValidationContext.Default.WithBilateralAgreements(true).WithAgreement(c => { seen.Add(c.Value); return ["no"]; }));

        var provided = Assert.IsAssignableFrom<System.Collections.IEnumerable>(Assert.Single(seen));
        Assert.NotEmpty(provided.Cast<object>());
    }

    [Fact]
    public void ByDefault_AgreementsAreEnabled_AndEveryUseIsAgreed() =>
        Assert.True(IsoValidationContext.Default.OtherProcessingRule.BilateralAgreementsEnabled);

    [Fact]
    public void TheComponentThatMustBeAgreed_IsAFailureWhereAgreementsAreNotEnabled_AndIsGivenToTheCallerWhereTheyAre()
    {
        var component = IsoSample.Minimal<ISubAccountIdentification10>();
        var validator = new SubAccountIdentification10Validator();

        var off = validator.ValidateWith(component, IsoValidationContext.Default.WithBilateralAgreements(false)).Errors.Where(e => e.ErrorCode == "SubSafekeepingReportingRule").ToList();
        var given = new List<AgreementCandidate>();
        var on = validator.ValidateWith(component, IsoValidationContext.Default.WithAgreement(c => { given.Add(c); return ["not in the agreement"]; })).Errors.Where(e => e.ErrorCode == "SubSafekeepingReportingRule").ToList();

        Assert.Contains("Data not allowed when bilateral agreements not enabled", Assert.Single(off).ErrorMessage);
        Assert.Contains("not in the agreement", Assert.Single(on).ErrorMessage);
        Assert.Same(component, Assert.Single(given).Value);
    }
}
