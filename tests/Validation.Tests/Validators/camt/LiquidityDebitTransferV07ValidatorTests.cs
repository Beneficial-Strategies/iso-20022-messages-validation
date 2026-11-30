// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation.camt;

public class LiquidityDebitTransferV07ValidatorTests
{
    private readonly LiquidityDebitTransferV07Validator _sut = new();

    private static IMessageHeader1 ValidMessageHeader() => IsoDataFactory.Make<IMessageHeader1>(b => b
        .Set(x => x.MessageIdentification).To("MSG-001"));

    private static ILiquidityDebitTransfer4 ValidLiquidityDebitTransfer() =>
        IsoDataFactory.Make<ILiquidityDebitTransfer4>(b => b
            .Set(x => x.TransferredAmount).To(IsoDataFactory.Make<Choices.Amount2Choice.IAmountWithCurrency>(b2 => b2
                .Set(x2 => x2.Currency).To("USD")
                .Set(x2 => x2.Amount).To(100m)))
            // Debtor is present: the specification asks for the account or the party, or both (the old hand-written validator did not).
            .Set(x => x.Debtor).To(IsoDataFactory.Make<IBranchAndFinancialInstitutionIdentification8>(b2 => b2
                .Set(x2 => x2.FinancialInstitutionIdentification).To(IsoDataFactory.Make<IFinancialInstitutionIdentification23>()))));

    private static ILiquidityDebitTransferV07 ValidMessage() =>
        IsoDataFactory.Make<ILiquidityDebitTransferV07>(b => b
            .Set(x => x.MessageHeader).To(ValidMessageHeader())
            .Set(x => x.LiquidityDebitTransfer).To(ValidLiquidityDebitTransfer()));

    [Fact]
    public void ValidMessage_NoValidationErrors()
    {
        _sut.TestValidate(ValidMessage()).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void SupplementaryData_Present_NoValidationError()
    {
        var msg = IsoDataFactory.With(ValidMessage(), b => b
            .Set(x => x.SupplementaryData).To([IsoDataFactory.Make<ISupplementaryData1>(b2 => b2
                .Set(x2 => x2.Envelope).To(new SupplementaryDataEnvelope1()))]));
        _sut.TestValidate(msg).ShouldNotHaveAnyValidationErrors();
    }
}
