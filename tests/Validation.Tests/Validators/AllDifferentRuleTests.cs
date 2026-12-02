// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.Messages.Validation.Components;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// A rule that says the rate types of the occurrences of a collection "must all be different" (<c>TaxRelatedRateRule</c> of <c>CorporateActionRate15</c>) is read as
/// <c>AllDifferent</c>: two occurrences with the same rate type code are refused, the codes themselves are what is compared, and a single occurrence is fine.
/// </summary>
public class AllDifferentRuleTests(Xunit.Abstractions.ITestOutputHelper output)
{
    private static IRateTypeAndAmountAndStatus6 Rate(TaxType4Code code) =>
        IsoDataFactory.With(IsoSample.Minimal<IRateTypeAndAmountAndStatus6>(), b => b
            .Set(x => x.RateType).To(IsoDataFactory.Make<Choices.RateType11Choice.ICode>(c => c.Set(x => x.Value).To(code))));

    private static List<FluentValidation.Results.ValidationFailure> Refusals(params TaxType4Code[] codes)
    {
        var message = IsoDataFactory.With(IsoSample.Minimal<ICorporateActionRate15>(), b => b
            .Set(x => x.TaxRelatedRate).To(codes.Select(Rate).ToList()));
        var result = new CorporateActionRate15Validator().Validate(message);
        return result.Errors.Where(e => e.ErrorCode == "TaxRelatedRateRule").ToList();
    }

    private static bool Refused(params TaxType4Code[] codes) => Refusals(codes).Count > 0;

    [Fact]
    public void TwoOccurrencesWithTheSameRateType_AreRefused()
    {
        var codes = Enum.GetValues<TaxType4Code>();
        Assert.True(Refused(codes[0], codes[1], codes[0]));
    }

    [Fact]
    public void ARepeat_NamesItsRowAndTheRowItRepeats_AndTheCode()
    {
        var codes = Enum.GetValues<TaxType4Code>();
        var refusal = Assert.Single(Refusals(codes[0], codes[1], codes[0]));

        Assert.Equal("TaxRelatedRate[2].RateType.Code", refusal.PropertyName);
        Assert.Contains("the same value as TaxRelatedRate[0].RateType.Code", refusal.ErrorMessage);
        Assert.Contains(codes[0].ToString(), refusal.ErrorMessage);
    }

    [Fact]
    public void ThreeOfAKind_NamesBothRepeats()
    {
        var code = Enum.GetValues<TaxType4Code>()[0];
        var refusals = Refusals(code, code, code);

        Assert.Equal(new[] { "TaxRelatedRate[1].RateType.Code", "TaxRelatedRate[2].RateType.Code" }, refusals.Select(r => r.PropertyName));
    }

    [Fact]
    public void SeveralRepeats_EachNamesItsRowAndTheFirstRowWithThatValue()
    {
        var c = Enum.GetValues<TaxType4Code>();
        var refusals = Refusals(c[0], c[1], c[0], c[1], c[0]);
        foreach (var r in refusals) output.WriteLine(r.ErrorMessage);

        Assert.Equal(
            new[] { "TaxRelatedRate[2].RateType.Code", "TaxRelatedRate[3].RateType.Code", "TaxRelatedRate[4].RateType.Code" },
            refusals.Select(r => r.PropertyName));
        Assert.Contains("the same value as TaxRelatedRate[1].RateType.Code", refusals[1].ErrorMessage);
        Assert.Contains("the same value as TaxRelatedRate[0].RateType.Code", refusals[2].ErrorMessage);
        Assert.Contains("the same value as TaxRelatedRate[0].RateType.Code", refusals[0].ErrorMessage);
    }

    [Fact]
    public void OccurrencesWithDifferentRateTypes_AreAccepted()
    {
        var codes = Enum.GetValues<TaxType4Code>();
        Assert.False(Refused(codes[0], codes[1]));
    }

    [Fact]
    public void ASingleOccurrence_IsAccepted()
    {
        Assert.False(Refused(Enum.GetValues<TaxType4Code>()[0]));
    }

    [Fact]
    public void ACallerCanSayWhichValuesAreTheSame_AndTheCodesThatItCallsTheSameAreRepeats()
    {
        var codes = Enum.GetValues<TaxType4Code>();
        var everythingIsTheSame = IsoValidationContext.Default.WithOccurrenceKey(c => c.Kind == OccurrenceKind.Value ? "any" : new object());
        var message = IsoDataFactory.With(IsoSample.Minimal<ICorporateActionRate15>(), b => b.Set(x => x.TaxRelatedRate).To(new[] { codes[0], codes[1] }.Select(Rate).ToList()));

        var refusals = new CorporateActionRate15Validator().ValidateWith(message, everythingIsTheSame).Errors.Where(e => e.ErrorCode == "TaxRelatedRateRule").ToList();

        Assert.Equal(new[] { "TaxRelatedRate[1].RateType.Code" }, refusals.Select(r => r.PropertyName));   // two different codes, one value for the caller
    }
}
