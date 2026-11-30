// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation.Components;

public class LimitIdentification8ValidatorTests
{
    private readonly LimitIdentification8Validator _sut = new();

    private static BeneficialStrategies.Iso20022.Choices.ILimitType1Choice ValidType() =>
        IsoDataFactory.Make<Choices.LimitType1Choice.ICode>(b => b
            .Set(x => x.Value).To(LimitType3Code.Multilateral));

    private static ILimitIdentification8 ValidMessage() => IsoDataFactory.Make<ILimitIdentification8>(b => b
        .Set(x => x.Type).To(ValidType()));

    [Fact]
    public void ValidMessage_NoValidationErrors()
    {
        _sut.TestValidate(ValidMessage()).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void AllOptionalFields_Present_NoValidationError()
    {
        var agent = IsoDataFactory.Make<IBranchAndFinancialInstitutionIdentification8>(b => b
            .Set(x => x.FinancialInstitutionIdentification).To(IsoDataFactory.Make<IFinancialInstitutionIdentification23>()));
        var msg = IsoDataFactory.With(ValidMessage(), b => b
            .Set(x => x.Type).To(IsoDataFactory.Make<Choices.LimitType1Choice.ICode>(b2 => b2
                .Set(x2 => x2.Value).To(LimitType3Code.Bilateral)))
            .Set(x => x.AccountIdentification).To(IsoDataFactory.Make<Choices.AccountIdentification4Choice.IIBAN>(b2 => b2
                .Set(x2 => x2.Value).To("DE89370400440532013000")))
            .Set(x => x.AccountOwner).To(agent)
            .Set(x => x.BilateralLimitCounterpartyIdentification).To(agent)
            .Set(x => x.SystemIdentification).To(IsoDataFactory.Make<Choices.SystemIdentification2Choice.ICountry>(b2 => b2
                .Set(x2 => x2.Value).To("DE"))));
        _sut.TestValidate(msg).ShouldNotHaveAnyValidationErrors();
    }

    // ── BilateralLimitCounterparty1Rule / BilateralLimitCounterparty2Rule ─────
    // Both are rules of the specification that the old hand-written validator lacked.

    private static IBranchAndFinancialInstitutionIdentification8 Counterparty() =>
        IsoDataFactory.Make<IBranchAndFinancialInstitutionIdentification8>(b => b
            .Set(x => x.FinancialInstitutionIdentification).To(IsoDataFactory.Make<IFinancialInstitutionIdentification23>()));

    [Theory]
    [InlineData(LimitType3Code.Bilateral)]
    [InlineData(LimitType3Code.NetBilateral)]
    [InlineData(LimitType3Code.IndirectBilateral)]
    public void BilateralTypeWithoutCounterparty_Violates_BilateralLimitCounterparty2Rule(LimitType3Code type)
    {
        var msg = IsoDataFactory.With(ValidMessage(), b => b
            .Set(x => x.Type).To(IsoDataFactory.Make<Choices.LimitType1Choice.ICode>(b2 => b2.Set(x2 => x2.Value).To(type))));
        Assert.Contains(_sut.Validate(msg).Errors, e => e.ErrorMessage.Contains("(BilateralLimitCounterparty2Rule)"));
    }

    [Fact]
    public void MultilateralTypeWithCounterparty_Violates_BilateralLimitCounterparty1Rule()
    {
        var msg = IsoDataFactory.With(ValidMessage(), b => b
            .Set(x => x.BilateralLimitCounterpartyIdentification).To(Counterparty()));
        Assert.Contains(_sut.Validate(msg).Errors, e => e.ErrorMessage.Contains("(BilateralLimitCounterparty1Rule)"));
    }
}
