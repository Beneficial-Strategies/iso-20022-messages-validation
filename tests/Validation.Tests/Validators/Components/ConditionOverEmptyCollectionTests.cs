// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation.Components;

/// <summary>
/// The condition of a rule that says "a value is X in the items of a collection" does not hold when there is no item. It did: the generated test
/// was <c>All(...)</c>, true of an empty list, so a transaction with a creditor account and no instruction for the creditor agent was refused by
/// <c>InstructionForCreditorAgentRule</c> ("if an instruction is CHQB, the creditor account is not allowed").
/// </summary>
public class ConditionOverEmptyCollectionTests
{
    private readonly CreditTransferTransaction50Validator _sut = new();

    private static IInstructionForCreditorAgent3 Instruction(ExternalCreditorAgentInstruction1Code code) =>
        IsoDataFactory.Make<IInstructionForCreditorAgent3>(b => b.Set(x => x.Code).To(code));

    private static ICreditTransferTransaction50 Transaction(bool creditorAccount, params ExternalCreditorAgentInstruction1Code[] instructions) =>
        IsoDataFactory.Make<ICreditTransferTransaction50>(b =>
        {
            b.Set(x => x.InstructionForCreditorAgent).To(instructions.Select(Instruction).ToList());
            if (creditorAccount) b.Set(x => x.CreditorAccount).To(IsoDataFactory.Make<ICashAccount40>());
        });

    private bool Refused(ICreditTransferTransaction50 t) =>
        _sut.Validate(t).Errors.Any(e => e.ErrorMessage.Contains("InstructionForCreditorAgentRule"));

    [Fact]
    public void CreditorAccount_WithNoInstruction_IsNotRefused() => Assert.False(Refused(Transaction(creditorAccount: true)));

    [Fact]
    public void CreditorAccount_WithAnInstructionThatIsNotCheque_IsNotRefused() =>
        Assert.False(Refused(Transaction(true, ExternalCreditorAgentInstruction1Code.PhoneBeneficiary)));

    [Fact]
    public void CreditorAccount_WithAChequeInstruction_IsRefused() =>
        Assert.True(Refused(Transaction(true, ExternalCreditorAgentInstruction1Code.PayCreditorByCheque)));

    [Fact]
    public void NoCreditorAccount_WithAChequeInstruction_IsNotRefused() =>
        Assert.False(Refused(Transaction(false, ExternalCreditorAgentInstruction1Code.PayCreditorByCheque)));
}
