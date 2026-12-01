// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.Messages.Validation.Components;
using BeneficialStrategies.Iso20022.sese;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// <c>SumAtMost</c> ("the sum of all occurrences of ReinvestmentDetails/ReinvestmentPercentage must not be greater than 100") names the collection and the sum;
/// <c>StartsWithOne</c> ("MessageName must start with sese.001, sese.002 ...") refuses another text and names the field.
/// </summary>
public class SumAndPrefixRuleTests(Xunit.Abstractions.ITestOutputHelper output)
{
    private static IReinvestment1 Reinvest(decimal percentage) =>
        IsoDataFactory.With(IsoSample.Minimal<IReinvestment1>(), b => b.Set(x => x.ReinvestmentPercentage).To(new PercentageRate(percentage)));

    private static List<FluentValidation.Results.ValidationFailure> Sum(params decimal[] percentages)
    {
        var account = IsoDataFactory.With(IsoSample.Minimal<IInvestmentAccount39>(), b => b.Set(x => x.ReinvestmentDetails).To(percentages.Select(Reinvest).ToList()));
        return new InvestmentAccount39Validator().Validate(account).Errors.Where(e => e.ErrorCode == "ReinvestmentPercentage1Rule").ToList();
    }

    [Fact]
    public void PercentagesThatSumToMoreThan100_AreRefusedAndTheCollectionIsNamed()
    {
        var refusal = Assert.Single(Sum(60, 70));
        output.WriteLine(refusal.ErrorMessage);

        Assert.Equal("ReinvestmentDetails", refusal.PropertyName);
        Assert.Contains("over its 2 occurrences is 130, more than 100", refusal.ErrorMessage);
    }

    [Fact]
    public void PercentagesThatSumToExactly100_AreAccepted() => Assert.Empty(Sum(60, 40));

    private static List<FluentValidation.Results.ValidationFailure> RelatedReference(string messageName)
    {
        var reference = IsoDataFactory.With(IsoSample.Minimal<Choices.References40Choice.IRelatedReference>(), r => r.Set(x => x.MessageName).To(new Max35Text(messageName)));
        var message = IsoDataFactory.With(IsoSample.Minimal<ITransferInstructionStatusReportV04>(), b => b.Set(x => x.Reference).To(reference));
        return new TransferInstructionStatusReportV04Validator().Validate(message).Errors.Where(e => e.ErrorCode == "RelatedReferenceRule" || e.ErrorMessage.Contains("(RelatedReferenceRule)")).ToList();
    }

    [Theory]
    [InlineData("sese.001.001.05")]
    [InlineData("sese.014")]
    public void AMessageNameThatStartsWithAListedIdentifier_IsAccepted(string name) => Assert.Empty(RelatedReference(name));

    [Fact]
    public void AnotherMessageName_IsRefused()
    {
        var refusal = Assert.Single(RelatedReference("pacs.008.001.10"));
        output.WriteLine(refusal.ErrorMessage);

        Assert.Contains("RelatedReferenceRule", refusal.ErrorMessage);
    }
}
