// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation.Components;

public class OriginalPaymentInstruction56ValidatorTests
{
    private readonly OriginalPaymentInstruction56Validator _sut = new();

    private static IOriginalPaymentInstruction56 ValidMessage() =>
        IsoDataFactory.Make<IOriginalPaymentInstruction56>(b => b
            .Set(x => x.OriginalPaymentInformationIdentification).To("PMTINF-001"));

    [Fact]
    public void ValidMessage_NoValidationErrors()
    {
        _sut.TestValidate(ValidMessage()).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void AllOptionalFields_Present_NoValidationError()
    {
        var msg = IsoDataFactory.With(ValidMessage(), b => b
            .Set(x => x.OriginalNumberOfTransactions).To("1")
            .Set(x => x.OriginalControlSum).To(100.00m)
            .Set(x => x.PaymentInformationStatus).To(ExternalPaymentGroupStatus1Code.AcceptedTechnicalValidation)
            .Set(x => x.StatusReasonInformation).To([IsoDataFactory.Make<IStatusReasonInformation14>()])
            .Set(x => x.NumberOfTransactionsPerStatus).To([
                IsoDataFactory.Make<INumberOfTransactionsPerStatus5>(b2 => b2
                    .Set(x2 => x2.DetailedNumberOfTransactions).To("1")
                    .Set(x2 => x2.DetailedStatus).To(ExternalPaymentTransactionStatus1Code.AcceptedTechnicalValidation)),
            ])
            .Set(x => x.TransactionInformationAndStatus).To([IsoDataFactory.Make<IPaymentTransaction178>()]));
        _sut.TestValidate(msg).ShouldNotHaveAnyValidationErrors();
    }

    private static IOriginalPaymentInstruction56 Instruction(ExternalPaymentGroupStatus1Code status, ExternalPaymentTransactionStatus1Code? transactionStatus) =>
        IsoDataFactory.Make<IOriginalPaymentInstruction56>(b => b
            .Set(x => x.OriginalPaymentInformationIdentification).To("PMT-001")
            .Set(x => x.PaymentInformationStatus).To(status)
            .Set(x => x.TransactionInformationAndStatus).To([
                IsoDataFactory.Make<IPaymentTransaction178>(b2 => b2.Set(x2 => x2.TransactionStatus).To(transactionStatus)),
            ]));

    private bool Broken(IOriginalPaymentInstruction56 msg, string rule) =>
        _sut.TestValidate(msg).Errors.Any(e => e.ErrorMessage.EndsWith($"({rule})."));

    [Fact]
    public void Accepted_TransactionRejected_BreaksPaymentInformationStatusAcceptedRule() =>
        Assert.True(Broken(Instruction(ExternalPaymentGroupStatus1Code.AcceptedCustomerProfile, ExternalPaymentTransactionStatus1Code.Rejected), "PaymentInformationStatusAcceptedRule"));

    [Fact]
    public void Accepted_TransactionAccepted_KeepsPaymentInformationStatusAcceptedRule() =>
        Assert.False(Broken(Instruction(ExternalPaymentGroupStatus1Code.AcceptedCustomerProfile, ExternalPaymentTransactionStatus1Code.AcceptedTechnicalValidation), "PaymentInformationStatusAcceptedRule"));

    [Fact]
    public void Pending_TransactionRejected_BreaksPaymentInformationStatusPendingRule() =>
        Assert.True(Broken(Instruction(ExternalPaymentGroupStatus1Code.Pending, ExternalPaymentTransactionStatus1Code.Rejected), "PaymentInformationStatusPendingRule"));

    [Fact]
    public void Pending_TransactionPending_KeepsPaymentInformationStatusPendingRule() =>
        Assert.False(Broken(Instruction(ExternalPaymentGroupStatus1Code.Pending, ExternalPaymentTransactionStatus1Code.Pending), "PaymentInformationStatusPendingRule"));

    [Fact]
    public void Rejected_TransactionAccepted_BreaksPaymentInformationStatusRejectedRule() =>
        Assert.True(Broken(Instruction(ExternalPaymentGroupStatus1Code.Rejected, ExternalPaymentTransactionStatus1Code.AcceptedTechnicalValidation), "PaymentInformationStatusRejectedRule"));

    [Fact]
    public void Rejected_TransactionRejectedOrAbsent_KeepsPaymentInformationStatusRejectedRule()
    {
        Assert.False(Broken(Instruction(ExternalPaymentGroupStatus1Code.Rejected, ExternalPaymentTransactionStatus1Code.Rejected), "PaymentInformationStatusRejectedRule"));
        Assert.False(Broken(Instruction(ExternalPaymentGroupStatus1Code.Rejected, null), "PaymentInformationStatusRejectedRule"));
    }

    [Fact]
    public void Received_TransactionWithStatus_BreaksPaymentInformationStatusReceivedRule() =>
        Assert.True(Broken(Instruction(ExternalPaymentGroupStatus1Code.Received, ExternalPaymentTransactionStatus1Code.Received), "PaymentInformationStatusReceivedRule"));

    [Fact]
    public void Received_TransactionWithoutStatus_KeepsPaymentInformationStatusReceivedRule() =>
        Assert.False(Broken(Instruction(ExternalPaymentGroupStatus1Code.Received, null), "PaymentInformationStatusReceivedRule"));
}
