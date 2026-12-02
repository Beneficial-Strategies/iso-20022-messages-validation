// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Choices.Counterparty3Choice;
using BeneficialStrategies.Iso20022.Messages.Samples;
using Microsoft.Extensions.DependencyInjection;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// The state of the validation reaches the rules of a validator that the container made, through a choice, its variant and a component:
/// <c>Counterparty3Choice</c> (the root) → its <c>Buyer</c> variant → <c>AlternatePartyIdentification2</c>, which carries a coexistence rule.
/// </summary>
public class IsoValidationContextDependencyInjectionTests
{
    private static ICounterparty3Choice BuyerWithAlternateIdentification(string text) =>
        IsoDataFactory.With(IsoSample.Minimal<IBuyer>(), b => b
            .Set(x => x.AlternateIdentification).To(IsoDataFactory.With(IsoSample.Minimal<IAlternatePartyIdentification2>(), p => p
                .Set(x => x.AlternateIdentification).To(text))));

    private static ServiceProvider Provider(Action<IServiceCollection>? before = null, Action<IServiceCollection>? after = null)
    {
        var services = new ServiceCollection();
        before?.Invoke(services);
        services.AddIso20022Validators(typeof(ICounterparty3Choice));
        after?.Invoke(services);
        return services.BuildServiceProvider();
    }

    private static bool Refused(FluentValidation.Results.ValidationResult result) =>
        result.Errors.Any(e => e.ErrorMessage.Contains("(Coexistence35to30TextFieldRule)"));

    private static readonly IsoValidationContext On = IsoValidationContext.Default.WithCoexistence(true);
    private static readonly IsoValidationContext Off = IsoValidationContext.Default.WithCoexistence(false);

    [Fact]
    public void WithoutARegisteredState_TheDefaultApplies()
    {
        using var provider = Provider();
        using var scope = provider.CreateScope();

        var result = scope.ServiceProvider.GetRequiredService<IValidator<ICounterparty3Choice>>().Validate(BuyerWithAlternateIdentification("a//b"));

        Assert.False(Refused(result));
    }

    [Fact]
    public void ARegisteredState_ReachesTheRulesOfTheChildren()
    {
        using var provider = Provider(before: s => s.AddSingleton(On));
        using var scope = provider.CreateScope();

        var result = scope.ServiceProvider.GetRequiredService<IValidator<ICounterparty3Choice>>().Validate(BuyerWithAlternateIdentification("a//b"));

        Assert.True(Refused(result));
    }

    [Fact]
    public void AStateRegisteredAfterTheValidators_IsTheOneThatApplies()
    {
        using var provider = Provider(after: s => s.AddSingleton(On));
        using var scope = provider.CreateScope();

        Assert.True(Refused(scope.ServiceProvider.GetRequiredService<IValidator<ICounterparty3Choice>>().Validate(BuyerWithAlternateIdentification("a//b"))));
    }

    [Fact]
    public void WhatTheCallerSuppliesForACall_WinsOverTheRegisteredState()
    {
        using var provider = Provider(before: s => s.AddSingleton(On));
        using var scope = provider.CreateScope();
        var sut = scope.ServiceProvider.GetRequiredService<IValidator<ICounterparty3Choice>>();
        var message = BuyerWithAlternateIdentification("a//b");

        Assert.True(Refused(sut.Validate(message)));
        Assert.False(Refused(sut.Validate(new ValidationContext<ICounterparty3Choice>(message).UseIsoContext(Off))));
    }

    [Fact]
    public void ADerivedState_IsRegisteredLikeAnyOther()
    {
        using var provider = Provider(before: s => s.AddSingleton<IsoValidationContext>(new CompanyState()));
        using var scope = provider.CreateScope();

        Assert.True(Refused(scope.ServiceProvider.GetRequiredService<IValidator<ICounterparty3Choice>>().Validate(BuyerWithAlternateIdentification("a//b"))));
    }

    [Fact]
    public void ConfigureIsoValidationContext_ChangesTheStateOfTheApplication_BeforeOrAfterTheValidators()
    {
        foreach (var before in new[] { true, false })
        {
            using var provider = before
                ? Provider(before: s => s.ConfigureIsoValidationContext(iso => iso.WithCoexistence(true)))
                : Provider(after: s => s.ConfigureIsoValidationContext(iso => iso.WithCoexistence(true)));
            using var scope = provider.CreateScope();

            Assert.True(Refused(scope.ServiceProvider.GetRequiredService<IValidator<ICounterparty3Choice>>().Validate(BuyerWithAlternateIdentification("a//b"))));
        }
    }

    [Fact]
    public void TheChangesAreAppliedInTheOrderOfTheCalls()
    {
        using var provider = Provider(before: s => s
            .ConfigureIsoValidationContext(iso => iso.WithCoexistence(true))
            .ConfigureIsoValidationContext(iso => iso.WithCoexistence(!iso.Coexistence35to30TextFieldRule.Iso15022CoexistenceEnabled)));
        using var scope = provider.CreateScope();

        Assert.False(Refused(scope.ServiceProvider.GetRequiredService<IValidator<ICounterparty3Choice>>().Validate(BuyerWithAlternateIdentification("a//b"))));
        Assert.False(scope.ServiceProvider.GetRequiredService<IsoValidationContext>().Coexistence35to30TextFieldRule.Iso15022CoexistenceEnabled);
    }

    // The state of one organization: the record is not sealed, so it can carry what only that organization's rules read.
    private sealed record CompanyState : IsoValidationContext
    {
        public CompanyState() => Coexistence35to30TextFieldRule = new CoexistenceRuleSettings { Iso15022CoexistenceEnabled = true };
    }
}
