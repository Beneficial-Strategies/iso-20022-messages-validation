// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation.Components;

public class SettlementInstruction14ValidatorTests
{
    private readonly SettlementInstruction14Validator _sut = new();

    private static ISettlementInstruction14 ValidMessage() =>
        IsoDataFactory.Make<ISettlementInstruction14>(b => b
            .Set(x => x.SettlementMethod).To(SettlementMethod2Code.ClearingSystem)
            .Set(x => x.ClearingSystem).To(IsoDataFactory.Make<Choices.ClearingSystemIdentification3Choice.ICode>(b2 => b2
                .Set(x2 => x2.Value).To(ExternalCashClearingSystem1Code.Target))));

    [Fact]
    public void ValidMessage_NoValidationErrors()
    {
        _sut.TestValidate(ValidMessage()).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void SettlementAccount_Present_NoValidationError()
    {
        // a settlement account is not allowed with the clearing system method (SettlementMethodClearingRule)
        var msg = IsoDataFactory.With(ValidMessage(), b => b
            .Set(x => x.SettlementMethod).To(SettlementMethod2Code.InstructedAgent)
            .Set(x => x.ClearingSystem).To(null)
            .Set(x => x.SettlementAccount).To(IsoDataFactory.Make<ICashAccount40>(b2 => b2
                .Set(x2 => x2.Identification).To(IsoDataFactory.Make<Choices.AccountIdentification4Choice.IIBAN>(b3 => b3
                    .Set(x3 => x3.Value).To("DE89370400440532013000"))))));
        _sut.TestValidate(msg).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ClearingSystem_Present_NoValidationError()
    {
        var msg = IsoDataFactory.With(ValidMessage(), b => b
            .Set(x => x.ClearingSystem).To(IsoDataFactory.Make<Choices.ClearingSystemIdentification3Choice.ICode>(b2 => b2
                .Set(x2 => x2.Value).To(ExternalCashClearingSystem1Code.Target))));
        _sut.TestValidate(msg).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ClearingSystemMethod_WithoutClearingSystem_BreaksSettlementMethodClearingRule()
    {
        var msg = IsoDataFactory.With(ValidMessage(), b => b.Set(x => x.ClearingSystem).To(null));
        Assert.Contains(_sut.TestValidate(msg).Errors, e => e.ErrorMessage.Contains("(SettlementMethodClearingRule)"));
    }

    [Fact]
    public void ClearingSystemMethod_WithSettlementAccount_BreaksSettlementMethodClearingRule()
    {
        var msg = IsoDataFactory.With(ValidMessage(), b => b
            .Set(x => x.SettlementAccount).To(IsoDataFactory.Make<ICashAccount40>()));
        Assert.Contains(_sut.TestValidate(msg).Errors, e => e.ErrorMessage.Contains("(SettlementMethodClearingRule)"));
    }

    [Fact]
    public void AgentMethod_WithClearingSystem_BreaksSettlementMethodAgentRule()
    {
        var msg = IsoDataFactory.With(ValidMessage(), b => b.Set(x => x.SettlementMethod).To(SettlementMethod2Code.InstructingAgent));
        Assert.Contains(_sut.TestValidate(msg).Errors, e => e.ErrorMessage.Contains("(SettlementMethodAgentRule)"));
    }
}
