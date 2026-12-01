// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation.Components;

public class SettlementInstruction15ValidatorTests
{
    private readonly SettlementInstruction15Validator _sut = new();

    private static ISettlementInstruction15 ValidMessage() =>
        IsoDataFactory.Make<ISettlementInstruction15>(b => b
            .Set(x => x.SettlementMethod).To(SettlementMethod1Code.InstructedAgent));

    [Fact]
    public void ValidMessage_NoValidationErrors()
    {
        _sut.TestValidate(ValidMessage()).ShouldNotHaveAnyValidationErrors();
    }

    private static IBranchAndFinancialInstitutionIdentification8 Agent() =>
        IsoDataFactory.Make<IBranchAndFinancialInstitutionIdentification8>(b => b
            .Set(x => x.FinancialInstitutionIdentification).To(IsoDataFactory.Make<IFinancialInstitutionIdentification23>()));

    private static ICashAccount40 Account() =>
        IsoDataFactory.Make<ICashAccount40>(b => b
            .Set(x => x.Identification).To(IsoDataFactory.Make<Choices.AccountIdentification4Choice.IIBAN>(b2 => b2
                .Set(x2 => x2.Value).To("DE89370400440532013000"))));

    private static IClearingSystemIdentification3Choice Clearing() =>
        IsoDataFactory.Make<Choices.ClearingSystemIdentification3Choice.IProprietary>(b => b.Set(x => x.Value).To("MYSYS"));

    // The settlement method decides what may be present: a message cannot carry every optional member at once.
    private static ISettlementInstruction15 Make(SettlementMethod1Code method, Action<IsoBuilder<ISettlementInstruction15>>? with = null) =>
        IsoDataFactory.Make<ISettlementInstruction15>(b =>
        {
            b.Set(x => x.SettlementMethod).To(method);
            with?.Invoke(b);
        });

    private bool Broken(ISettlementInstruction15 msg, string rule) =>
        _sut.TestValidate(msg).Errors.Any(e => e.ErrorMessage.EndsWith($"({rule})."));

    [Fact]
    public void Cover_WithBothAgentsTheirAccountsAndAThirdAgent_NoValidationErrors()
    {
        var msg = Make(SettlementMethod1Code.CoverMethod, b => b
            .Set(x => x.InstructedReimbursementAgent).To(Agent())
            .Set(x => x.InstructedReimbursementAgentAccount).To(Account())
            .Set(x => x.InstructingReimbursementAgent).To(Agent())
            .Set(x => x.InstructingReimbursementAgentAccount).To(Account())
            .Set(x => x.ThirdReimbursementAgent).To(Agent())
            .Set(x => x.ThirdReimbursementAgentAccount).To(Account()));
        _sut.TestValidate(msg).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ClearingSystemMethod_WithAClearingSystem_NoValidationErrors()
    {
        _sut.TestValidate(Make(SettlementMethod1Code.ClearingSystem, b => b.Set(x => x.ClearingSystem).To(Clearing()))).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void InstructedAgentMethod_WithASettlementAccount_NoValidationErrors()
    {
        _sut.TestValidate(Make(SettlementMethod1Code.InstructedAgent, b => b.Set(x => x.SettlementAccount).To(Account()))).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(SettlementMethod1Code.InstructedAgent)]
    [InlineData(SettlementMethod1Code.InstructingAgent)]
    public void InstructedOrInstructingAgentMethod_WithAClearingSystem_BreaksSettlementMethodAgentRule(SettlementMethod1Code method) =>
        Assert.True(Broken(Make(method, b => b.Set(x => x.ClearingSystem).To(Clearing())), "SettlementMethodAgentRule"));

    [Fact]
    public void InstructedAgentMethod_WithAReimbursementAgent_BreaksSettlementMethodAgentRule() =>
        Assert.True(Broken(Make(SettlementMethod1Code.InstructedAgent, b => b.Set(x => x.InstructingReimbursementAgent).To(Agent())), "SettlementMethodAgentRule"));

    [Fact]
    public void Cover_WithASettlementAccountOrAClearingSystem_BreaksSettlementMethodCoverRule()
    {
        Assert.True(Broken(Make(SettlementMethod1Code.CoverMethod, b => b.Set(x => x.SettlementAccount).To(Account())), "SettlementMethodCoverRule"));
        Assert.True(Broken(Make(SettlementMethod1Code.CoverMethod, b => b.Set(x => x.ClearingSystem).To(Clearing())), "SettlementMethodCoverRule"));
    }

    [Fact]
    public void Cover_WithoutAReimbursementAgent_BreaksSettlementMethodCoverAgentRule() =>
        Assert.True(Broken(Make(SettlementMethod1Code.CoverMethod), "SettlementMethodCoverAgentRule"));

    [Fact]
    public void Cover_WithOneReimbursementAgent_KeepsSettlementMethodCoverAgentRule() =>
        Assert.False(Broken(Make(SettlementMethod1Code.CoverMethod, b => b.Set(x => x.InstructingReimbursementAgent).To(Agent())), "SettlementMethodCoverAgentRule"));

    [Fact]
    public void ClearingSystemMethod_WithASettlementAccountOrAReimbursementAgent_BreaksSettlementMethodClearingRule()
    {
        Assert.True(Broken(Make(SettlementMethod1Code.ClearingSystem, b => b.Set(x => x.SettlementAccount).To(Account())), "SettlementMethodClearingRule"));
        Assert.True(Broken(Make(SettlementMethod1Code.ClearingSystem, b => b.Set(x => x.InstructedReimbursementAgent).To(Agent())), "SettlementMethodClearingRule"));
    }

    [Fact]
    public void ThirdReimbursementAgent_WithoutBothOtherAgents_BreaksThirdReimbursementAgentRule()
    {
        Assert.True(Broken(Make(SettlementMethod1Code.CoverMethod, b => b
            .Set(x => x.ThirdReimbursementAgent).To(Agent())
            .Set(x => x.InstructingReimbursementAgent).To(Agent())), "ThirdReimbursementAgentRule"));
        Assert.False(Broken(Make(SettlementMethod1Code.CoverMethod, b => b
            .Set(x => x.ThirdReimbursementAgent).To(Agent())
            .Set(x => x.InstructingReimbursementAgent).To(Agent())
            .Set(x => x.InstructedReimbursementAgent).To(Agent())), "ThirdReimbursementAgentRule"));
    }

    [Fact]
    public void AnAgentAccount_WithoutItsAgent_BreaksTheRuleOfTheAccount()
    {
        Assert.True(Broken(Make(SettlementMethod1Code.CoverMethod, b => b.Set(x => x.InstructingReimbursementAgentAccount).To(Account())), "InstructingReimbursementAgentAccountRule"));
        Assert.True(Broken(Make(SettlementMethod1Code.CoverMethod, b => b.Set(x => x.InstructedReimbursementAgentAccount).To(Account())), "InstructedReimbursementAgentAccountRule"));
        Assert.True(Broken(Make(SettlementMethod1Code.CoverMethod, b => b.Set(x => x.ThirdReimbursementAgentAccount).To(Account())), "ThirdReimbursementAgentAccountRule"));
        Assert.False(Broken(Make(SettlementMethod1Code.CoverMethod, b => b
            .Set(x => x.InstructingReimbursementAgent).To(Agent())
            .Set(x => x.InstructingReimbursementAgentAccount).To(Account())), "InstructingReimbursementAgentAccountRule"));
    }
}
