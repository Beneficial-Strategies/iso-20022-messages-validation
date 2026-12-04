// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.camt;
using BeneficialStrategies.Iso20022.Components;
using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.Messages.Validation.camt;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// The rules that say what the supplementary data of a message may not hold (information about a transaction, a party, a benchmark; use without approval). The message cannot tell, so each block is given
/// to the caller, whose errors are the failures; by default the caller finds none.
/// </summary>
public class SupplementaryDataRuleTests
{
    private static IBankToCustomerStatementV10 WithBlocks(int count) =>
        IsoDataFactory.With(IsoSample.Minimal<IBankToCustomerStatementV10>(), b => b.Set(x => x.SupplementaryData).To(Enumerable.Range(0, count).Select(_ => IsoSample.Minimal<ISupplementaryData1>()).ToList()));

    private static List<FluentValidation.Results.ValidationFailure> Failures(IBankToCustomerStatementV10 message, IsoValidationContext state) =>
        new BankToCustomerStatementV10Validator().ValidateWith(message, state).Errors.Where(e => e.ErrorCode == "SupplementaryDataRule").ToList();

    [Fact]
    public void ByDefault_TheCallerFindsNoError_AndTheRulePasses() => Assert.Empty(Failures(WithBlocks(2), IsoValidationContext.Default));

    [Fact]
    public void EachErrorTheCallerReturns_IsAFailure_NamingTheBlock()
    {
        var state = IsoValidationContext.Default.WithSupplementaryDataCheck(c => ["it is about a transaction", "and about a party"]);

        var failures = Failures(WithBlocks(2), state);

        Assert.Equal(4, failures.Count);
        Assert.Contains(failures, f => f.PropertyName == "SupplementaryData[1]" && f.ErrorMessage.Contains("and about a party"));
    }

    [Fact]
    public void TheCallerIsGivenEachBlock_WithTheRuleAndTheType()
    {
        var asked = new List<SupplementaryDataCandidate>();
        _ = Failures(WithBlocks(3), IsoValidationContext.Default.WithSupplementaryDataCheck(c => { asked.Add(c); return []; }));

        Assert.Equal(3, asked.Count);
        Assert.All(asked, c => { Assert.Equal("SupplementaryDataRule", c.Rule); Assert.Equal("BankToCustomerStatementV10", c.Type); Assert.NotNull(c.Block); });
    }

    [Fact]
    public void AMessageWithNoBlock_AsksNothing()
    {
        var asked = 0;
        _ = Failures(WithBlocks(0), IsoValidationContext.Default.WithSupplementaryDataCheck(c => { asked++; return ["no"]; }));
        Assert.Equal(0, asked);
    }

    [Fact]
    public void TheRuleCanBeTurnedOff_ByItsSeverity()
    {
        var on = IsoValidationContext.Default.WithSupplementaryDataCheck(_ => ["no"]);

        Assert.Single(Failures(WithBlocks(1), on));
        Assert.Empty(Failures(WithBlocks(1), on with { SupplementaryDataRule = on.SupplementaryDataRule with { Severity = RuleSeverity.None } }));
    }
}
