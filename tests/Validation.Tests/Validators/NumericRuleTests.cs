// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Amounts;
using BeneficialStrategies.Iso20022.Messages.Validation.Components;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>The rules of the specification that compare numbers: not zero, a sum of two elements, a difference.</summary>
public class NumericRuleTests
{
    private static ActiveCurrencyAndAmount Eur(decimal amount) => new() { Currency = "EUR", Amount = amount };

    private static bool Fails<T>(IValidator<T> validator, T value, string rule) => validator.Validate(value).Errors.Any(e => e.ErrorCode == rule || e.ErrorMessage.Contains(rule));

    [Theory]
    [InlineData("0", true)]
    [InlineData("0.00", true)]
    [InlineData("1.5", false)]
    public void AMultiplier_IsNotZero(string multiplier, bool fails)
    {
        var value = IsoDataFactory.Make<ISecurityInstrumentDescription2>(b => b
            .Set(x => x.Multiplier).To(new BaseOneRate(decimal.Parse(multiplier, System.Globalization.CultureInfo.InvariantCulture))));

        Assert.Equal(fails, Fails(new SecurityInstrumentDescription2Validator(), value, "MultiplierRule"));
    }

    [Theory]
    [InlineData(100, false)]
    [InlineData(90, true)]
    public void TheTotalOfTheYear_IsTheSumOfItsComponents(int total, bool fails)
    {
        var value = IsoDataFactory.Make<ISubscriptionInformation1>(b => b
            .Set(x => x.EquityComponent).To(Eur(60))
            .Set(x => x.CashComponent).To(Eur(40))
            .Set(x => x.TotalAmountYearToDate).To(Eur(total)));

        Assert.Equal(fails, Fails(new SubscriptionInformation1Validator(), value, "TotalAmountYearToDateRule"));
    }

    [Theory]
    [InlineData(90, false)]
    [InlineData(80, true)]
    public void TheRequestedFee_IsTheStandardFeeLessTheDiscount(int requested, bool fails)
    {
        var value = IsoDataFactory.Make<IFee1>(b => b
            .Set(x => x.StandardAmount).To(Eur(100))
            .Set(x => x.DiscountDetails).To(IsoDataFactory.Make<IChargeOrCommissionDiscount1>(d => d.Set(y => y.Amount).To(Eur(10))))
            .Set(x => x.RequestedAmount).To(Eur(requested)));

        Assert.Equal(fails, Fails(new Fee1Validator(), value, "StandardFeeAmountCalculation"));
    }
}
