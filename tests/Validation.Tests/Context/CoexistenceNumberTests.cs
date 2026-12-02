// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.Messages.Validation.Components;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// <c>CoexistenceAmountRule</c> and <c>CoexistenceQuantityRule</c>: during the coexistence with ISO 15022 an amount or a quantity is at most 15 characters, the decimal point
/// included. The length is that of the text the serializer writes: the invariant culture, a sign when there is one, the digits as given (a trailing zero counts), no currency.
/// </summary>
public class CoexistenceNumberTests
{
    private static readonly IsoValidationContext On = IsoValidationContext.Default.WithCoexistence(true);

    private static IAmountAndDirection7 Amount(decimal amount) =>
        IsoDataFactory.With(IsoSample.Minimal<IAmountAndDirection7>(), b => b.Set(x => x.Amount).To(new ActiveCurrencyAndAmount { Currency = "EUR", Amount = amount }));

    private static List<FluentValidation.Results.ValidationFailure> AmountRefusals(decimal amount, IsoValidationContext? state = null) =>
        new AmountAndDirection7Validator().ValidateWith(Amount(amount), state ?? On).Errors.Where(e => e.ErrorCode == "CoexistenceAmountRule").ToList();

    [Fact]
    public void AnAmountOfFifteenCharacters_IsAccepted() => Assert.Empty(AmountRefusals(123456789012.34m));   // 12 digits, the point, 2 digits

    [Fact]
    public void AnAmountOfSixteenCharacters_IsRefusedAndNamed()
    {
        var refusal = Assert.Single(AmountRefusals(1234567890123.45m));

        Assert.Equal("Amount", refusal.PropertyName);
        Assert.Contains("longer than 15 characters (16)", refusal.ErrorMessage);
        Assert.DoesNotContain("1234567890123", refusal.ErrorMessage);   // the number is not echoed
    }

    [Fact]
    public void ATrailingZeroCounts_BecauseTheSerializerWritesIt() => Assert.Single(AmountRefusals(1234567890123.40m));   // "1234567890123.40" is 16

    [Fact]
    public void TheCurrencyIsNotPartOfTheLength() => Assert.Empty(AmountRefusals(123456789012.34m));

    [Fact]
    public void WithoutTheCoexistence_NothingIsChecked() => Assert.Empty(AmountRefusals(1234567890123.45m, IsoValidationContext.Default));

    private static List<FluentValidation.Results.ValidationFailure> QuantityRefusals(Choices.IFinancialInstrumentQuantity1Choice quantity) =>
        new SignedQuantityFormat2Validator()
            .ValidateWith(IsoDataFactory.With(IsoSample.Minimal<ISignedQuantityFormat2>(), b => b.Set(x => x.Quantity).To(quantity)), On)
            .Errors.Where(e => e.ErrorCode == "CoexistenceQuantityRule").ToList();

    [Fact]
    public void TheUnitsOfAQuantity_AreCounted()
    {
        Assert.Empty(QuantityRefusals(IsoDataFactory.Make<Choices.FinancialInstrumentQuantity1Choice.IUnit>(b => b.Set(x => x.Value).To(new DecimalNumber(1234567890123.5m)))));
        var refusal = Assert.Single(QuantityRefusals(IsoDataFactory.Make<Choices.FinancialInstrumentQuantity1Choice.IUnit>(b => b.Set(x => x.Value).To(new DecimalNumber(12345678901234.5m)))));

        Assert.Equal("Quantity.Value", refusal.PropertyName);
    }

    private static Choices.IFinancialInstrumentQuantity1Choice Units(decimal units) =>
        IsoDataFactory.Make<Choices.FinancialInstrumentQuantity1Choice.IUnit>(b => b.Set(x => x.Value).To(new DecimalNumber(units)));

    [Fact]
    public void TheSignCounts_WhereTheTypeAllowsOne()
    {
        // an amount type refuses a negative number ("not negative"), so only a quantity can carry a sign
        Assert.Empty(QuantityRefusals(Units(-123456789012.3m)));         // "-123456789012.3" is 15
        Assert.Single(QuantityRefusals(Units(-1234567890123.4m)));       // "-1234567890123.4" is 16
    }

    [Fact]
    public void EveryVariantOfTheChoice_IsCounted_TheFaceAmountToo()
    {
        var refusal = Assert.Single(QuantityRefusals(IsoDataFactory.Make<Choices.FinancialInstrumentQuantity1Choice.IFaceAmount>(b => b.Set(x => x.Value).To(new ImpliedCurrencyAndAmount(12345678901234.5m)))));

        Assert.Equal("Quantity.Value", refusal.PropertyName);
    }
}
