// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.Messages.Validation.Components;
using FluentValidation.TestHelper;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>What a test needs to run a rule with different states: one line for each case. These tests are also the examples of how to write them.</summary>
public class IsoValidationContextTestingTests
{
    private readonly AlternatePartyIdentification2Validator _sut = new();

    private static IAlternatePartyIdentification2 Party(string text) =>
        IsoDataFactory.With(IsoSample.Minimal<IAlternatePartyIdentification2>(), b => b.Set(x => x.AlternateIdentification).To(text));

    [Fact]
    public void ValidateWith_AStateGivenAsAValue()
    {
        Assert.Empty(_sut.ValidateWith(Party("a//b"), IsoValidationContext.Default.WithCoexistence(false)).Errors.Where(IsTheCoexistenceRule));
        Assert.NotEmpty(_sut.ValidateWith(Party("a//b"), IsoValidationContext.Default.WithCoexistence(true)).Errors.Where(IsTheCoexistenceRule));
    }

    [Fact]
    public void ValidateWith_AStateGivenAsAChangeOfTheDefault()
    {
        Assert.NotEmpty(_sut.ValidateWith(Party("a//b"), iso => iso.WithCoexistence(true)).Errors.Where(IsTheCoexistenceRule));
        Assert.NotEmpty(_sut.ValidateWith(Party("a//b"), iso => iso with { Iso15022CoexistenceEnabled = () => true }).Errors.Where(IsTheCoexistenceRule));
    }

    [Fact]
    public async Task ValidateWithAsync_TheSameInTheAsynchronousForm()
    {
        var result = await _sut.ValidateWithAsync(Party("a//b"), IsoValidationContext.Default.WithCoexistence(true));

        Assert.NotEmpty(result.Errors.Where(IsTheCoexistenceRule));
    }

    [Fact]
    public void TestValidateWith_IsFluentValidationsTestHelperWithAState()
    {
        _sut.TestValidateWith(Party("a//b"), iso => iso.WithCoexistence(true)).ShouldHaveAnyValidationError().WithErrorCode("PredicateValidator");
        _sut.TestValidateWith(Party("a//b"), iso => iso.WithCoexistence(false)).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(false, "a//b", false)]
    [InlineData(true, "a//b", true)]
    [InlineData(true, "fine", false)]
    public void OneTestForManyStates(bool coexistence, string text, bool refused) =>
        Assert.Equal(refused, _sut.ValidateWith(Party(text), iso => iso.WithCoexistence(coexistence)).Errors.Any(IsTheCoexistenceRule));

    [Fact]
    public void TheDateOfProcessing_IsFixedForARule()
    {
        var iso = IsoValidationContext.Default.WithProcessingDate(new DateTime(2026, 1, 31, 17, 45, 0));

        Assert.Equal(new DateTime(2026, 1, 31), iso.CurrentProcessingDate());
    }

    [Fact]
    public void TheConveniences_KeepTheTypeOfADerivedState()
    {
        IsoValidationContext company = new CompanyState();

        Assert.IsType<CompanyState>(company.WithCoexistence(true));
        Assert.IsType<CompanyState>(company.WithProcessingDate(new DateTime(2026, 1, 31)));
    }

    // ── What a container passes down, seen by a probe where the child would be ───────────────────────────────────────────

    public interface IContainer { bool Legacy { get; } IAlternatePartyIdentification2 Party { get; } }
    private sealed record Container(bool Legacy, IAlternatePartyIdentification2 Party) : IContainer;

    private sealed class ContainerValidator : AbstractValidator<IContainer>
    {
        public ContainerValidator(IValidator<IAlternatePartyIdentification2> child) => RuleFor(x => x.Party).SetValidator(child);

        protected override bool PreValidate(ValidationContext<IContainer> context, FluentValidation.Results.ValidationResult result)
        {
            if (context.InstanceToValidate.Legacy) ((IValidationContext)context).SetIsoScope(iso => iso.WithCoexistence(true));
            return true;
        }
    }

    [Fact]
    public void AProbe_ShowsWhatTheContainerPassesToItsChild()
    {
        var probe = new IsoStateProbe<IAlternatePartyIdentification2>();
        var sut = new ContainerValidator(probe);

        sut.Validate(new Container(false, Party("x")));
        sut.Validate(new Container(true, Party("x")));
        sut.ValidateWith(new Container(false, Party("x")), iso => iso.WithCoexistence(true)); // what the caller supplies applies to a container that sets nothing

        Assert.Equal([false, true, true], probe.Coexistence);
    }

    private static bool IsTheCoexistenceRule(FluentValidation.Results.ValidationFailure e) => e.ErrorMessage.Contains("(Coexistence35to30TextFieldRule)");

    private sealed record CompanyState : IsoValidationContext;
}
