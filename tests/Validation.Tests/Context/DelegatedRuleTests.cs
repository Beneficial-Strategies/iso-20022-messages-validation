// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.camt;
using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.Messages.Validation.camt;
using BeneficialStrategies.Iso20022.Messages.Validation.Components;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// The rules that the message cannot decide, and the guidelines: the object is given to the caller, each error it returns is a failure, and by default nothing is returned.
/// </summary>
public class DelegatedRuleTests
{
    // SettlementDetails... rules that are known issues and a guideline are found on the validators of the messages; the statement of camt.053 has several of each.
    private static IBankToCustomerStatementV10 Statement() => IsoSample.Minimal<IBankToCustomerStatementV10>();

    private static List<FluentValidation.Results.ValidationFailure> Failures(IsoValidationContext state) =>
        new BankToCustomerStatementV10Validator().ValidateWith(Statement(), state).Errors.ToList();

    [Fact]
    public void ByDefault_TheCallerReturnsNothing_SoNoRuleFailsOnItsAccount()
    {
        var byDefault = Failures(IsoValidationContext.Default);
        var judged = Failures(IsoValidationContext.Default.WithRuleJudgement(_ => ["not acceptable"]));

        Assert.DoesNotContain(byDefault, f => f.ErrorMessage.Contains("not acceptable"));
        Assert.True(judged.Count > byDefault.Count, "the judgement of the caller adds failures; the default adds none");
    }

    [Fact]
    public void EveryRuleTheMessageCannotDecide_IsGivenToTheCaller_WithTheObjectBeingExamined()
    {
        var asked = new List<DelegatedRuleCandidate>();

        _ = Failures(IsoValidationContext.Default.WithRuleJudgement(c => { asked.Add(c); return []; }));

        Assert.NotEmpty(asked);
        Assert.All(asked, c =>
        {
            Assert.False(string.IsNullOrEmpty(c.Rule));
            Assert.False(string.IsNullOrEmpty(c.Text));
            Assert.NotNull(c.Data);
        });
    }

    [Fact]
    public void EachErrorTheCallerReturns_IsAFailureOfThatRule_AnError()
    {
        var failures = Failures(IsoValidationContext.Default.WithRuleJudgement(c => [$"{c.Rule} is not acceptable here"]));

        var failure = failures.First(f => f.ErrorMessage.Contains("is not acceptable here"));
        Assert.Equal(FluentValidation.Severity.Error, failure.Severity);
        Assert.EndsWith("Rule", failure.ErrorCode);
    }

    [Fact]
    public void AGuideline_IsGivenToTheCaller_AndItsDeparturesAreWarningsByDefault()
    {
        var failures = Failures(IsoValidationContext.Default.WithGuidelineCheck(c => [new GuidelineViolation("departs from the guideline", "Narrative")]));

        Assert.NotEmpty(failures);
        Assert.All(failures.Where(f => f.ErrorMessage.Contains("departs from the guideline")), f => Assert.Equal(FluentValidation.Severity.Warning, f.Severity));
    }

    [Fact]
    public void ARuleThatTheCallerTurnsOff_IsNotAsked()
    {
        var asked = 0;
        var state = IsoValidationContext.Default.WithRuleJudgement(c => { asked++; return ["no"]; }).SetAllSeverity(RuleSeverity.None);

        _ = Failures(state);

        Assert.Equal(0, asked);
    }
}
