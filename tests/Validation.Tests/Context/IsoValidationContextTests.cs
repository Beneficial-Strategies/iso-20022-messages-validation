// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.Messages.Validation.Components;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

public class IsoValidationContextTests
{
    private static readonly IsoValidationContext CoexistenceOn = new() { Iso15022CoexistenceEnabled = () => true };

    private static IAlternatePartyIdentification2 Party(string alternateIdentification) =>
        IsoDataFactory.With(IsoSample.Minimal<IAlternatePartyIdentification2>(), b => b
            .Set(x => x.AlternateIdentification).To(alternateIdentification));

    private static bool IsRefusedByTheCoexistenceRule(FluentValidation.Results.ValidationResult result) =>
        result.Errors.Any(e => e.ErrorMessage.Contains("(Coexistence35to30TextFieldRule)"));

    private static FluentValidation.Results.ValidationResult Validate(IAlternatePartyIdentification2 party, IsoValidationContext? iso)
    {
        var context = new ValidationContext<IAlternatePartyIdentification2>(party);
        if (iso is not null) context.UseIsoContext(iso);
        return new AlternatePartyIdentification2Validator().Validate(context);
    }

    [Theory]
    [InlineData("a//b")]
    [InlineData("/starts")]
    [InlineData("ends/")]
    [InlineData("0123456789012345678901234567890")] // 31 characters
    public void WithoutAState_TheCoexistenceRulesAreNotChecked(string text)
    {
        Assert.False(IsRefusedByTheCoexistenceRule(Validate(Party(text), null)));
    }

    [Theory]
    [InlineData("a//b", true)]
    [InlineData("/starts", true)]
    [InlineData("ends/", true)]
    [InlineData("0123456789012345678901234567890", true)] // 31 characters
    [InlineData("012345678901234567890123456789", false)] // 30 characters
    [InlineData("in/side", false)]
    public void WhenTheCoexistenceIsInForce_TheRuleIsChecked(string text, bool refused)
    {
        Assert.Equal(refused, IsRefusedByTheCoexistenceRule(Validate(Party(text), CoexistenceOn)));
    }

    [Fact]
    public void TheDelegateIsReadWhenTheRuleIsEvaluated()
    {
        var on = false;
        var iso = new IsoValidationContext { Iso15022CoexistenceEnabled = () => on };
        var party = Party("a//b");

        Assert.False(IsRefusedByTheCoexistenceRule(Validate(party, iso)));
        on = true;
        Assert.True(IsRefusedByTheCoexistenceRule(Validate(party, iso)));
    }

    [Fact]
    public void ANullIdentification_IsNotRefused()
    {
        var sut = new SafekeepingPlaceTypeAndText2Validator();
        var item = IsoDataFactory.With(IsoSample.Minimal<ISafekeepingPlaceTypeAndText2>(), b => b.Set(x => x.Identification).To(null));
        Assert.DoesNotContain(sut.Validate(new ValidationContext<ISafekeepingPlaceTypeAndText2>(item).UseIsoContext(CoexistenceOn)).Errors, e => e.ErrorMessage.Contains("Coexistence35to30"));
    }

    [Fact]
    public void ASecondRuleOnAnotherTypeReadsTheSameState()
    {
        var sut = new SafekeepingPlaceTypeAndText2Validator();
        var item = IsoDataFactory.With(IsoSample.Minimal<ISafekeepingPlaceTypeAndText2>(), b => b.Set(x => x.Identification).To("a//b"));
        Assert.DoesNotContain(sut.Validate(item).Errors, e => e.ErrorMessage.Contains("Coexistence35to30"));
        Assert.Contains(sut.Validate(new ValidationContext<ISafekeepingPlaceTypeAndText2>(item).UseIsoContext(CoexistenceOn)).Errors, e => e.ErrorMessage.Contains("Coexistence35to30"));
    }

    // ── A container that changes the state for what is below it ─────────────────────────────────────────────────────────────

    public interface IChannel { bool LegacyChannel { get; } IAlternatePartyIdentification2 Party { get; } }
    private sealed record Channel(bool LegacyChannel, IAlternatePartyIdentification2 Party) : IChannel;
    public interface IBatch { IEnumerable<IChannel> Channels { get; } }
    private sealed record Batch(IEnumerable<IChannel> Channels) : IBatch;

    // The validator of a channel switches the coexistence on for its own party when the channel is a legacy one. The validator of the party does not know.
    private sealed class ChannelValidator : AbstractValidator<IChannel>
    {
        public ChannelValidator() => RuleFor(x => x.Party).SetValidator(new AlternatePartyIdentification2Validator());

        protected override bool PreValidate(ValidationContext<IChannel> context, FluentValidation.Results.ValidationResult result)
        {
            if (context.InstanceToValidate.LegacyChannel) ((IValidationContext)context).SetIsoScope(iso => iso with { Iso15022CoexistenceEnabled = () => true });
            return true;
        }
    }

    private sealed class BatchValidator : AbstractValidator<IBatch>
    {
        public BatchValidator() => RuleForEach(x => x.Channels).SetValidator(new ChannelValidator());
    }

    [Fact]
    public void AContainerCanSwitchTheStateOnForItsOwnItemsOnly()
    {
        var batch = new Batch([
            new Channel(false, Party("a//b")),   // not legacy: the root state applies (off)
            new Channel(true, Party("a//b")),    // legacy: on for this item
            new Channel(false, Party("a//b")),   // not legacy again: the scope of the previous item is gone
        ]);

        var errors = new BatchValidator().Validate(batch).Errors.Where(e => e.ErrorMessage.Contains("Coexistence35to30")).Select(e => e.PropertyName).ToList();

        Assert.Single(errors);
        Assert.StartsWith("Channels[1]", errors[0]);
    }

    [Fact]
    public void ConcurrentValidations_WithDifferentScopes_DoNotSeeEachOthersState()
    {
        var validator = new BatchValidator(); // one shared validator tree, as the container hands it out
        var failures = new System.Collections.Concurrent.ConcurrentBag<string>();

        Parallel.For(0, 4000, new ParallelOptions { MaxDegreeOfParallelism = 16 }, i =>
        {
            // each validation has its own pattern of legacy and non-legacy channels, and its own caller state
            var legacy = Enumerable.Range(0, 5).Select(k => (i >> k & 1) == 1).ToArray();
            var callerOn = i % 3 == 0;
            var batch = new Batch(legacy.Select(l => (IChannel)new Channel(l, Party("a//b"))).ToList());
            var context = new ValidationContext<IBatch>(batch);
            if (callerOn) context.UseIsoContext(CoexistenceOn);

            var refused = validator.Validate(context).Errors
                .Where(e => e.ErrorMessage.Contains("Coexistence35to30"))
                .Select(e => e.PropertyName.Substring(0, "Channels[0]".Length))
                .Distinct()
                .Order()
                .ToArray();
            var expected = Enumerable.Range(0, 5).Where(k => callerOn || legacy[k]).Select(k => $"Channels[{k}]").ToArray();

            if (!refused.SequenceEqual(expected)) failures.Add($"{i}: expected [{string.Join(",", expected)}] got [{string.Join(",", refused)}]");
        });

        Assert.Empty(failures);
    }

    [Fact]
    public async Task ConcurrentAsyncValidations_WithDifferentScopes_DoNotSeeEachOthersState()
    {
        var validator = new BatchValidator();
        var tasks = Enumerable.Range(0, 400).Select(async i =>
        {
            var legacy = i % 2 == 0;
            var batch = new Batch([new Channel(legacy, Party("a//b"))]);
            await Task.Yield();
            var result = await validator.ValidateAsync(batch);
            return (legacy, refused: result.Errors.Any(e => e.ErrorMessage.Contains("Coexistence35to30")));
        });

        foreach (var (legacy, refused) in await Task.WhenAll(tasks)) Assert.Equal(legacy, refused);
    }

    // ── A rule written by hand that validates another object ───────────────────────────────────────────────────────────────

    public enum HowTheChildIsValidated { ValidateChild, PlainCall, Separately }

    private sealed class RuleByHandValidator : AbstractValidator<IChannel>
    {
        public RuleByHandValidator(HowTheChildIsValidated how)
        {
            var party = new AlternatePartyIdentification2Validator();
            RuleFor(x => x).Custom((x, ctx) =>
            {
                switch (how)
                {
                    case HowTheChildIsValidated.ValidateChild:
                        ctx.ValidateChild(party, x.Party); // the failures of the child join the validation in progress
                        break;
                    case HowTheChildIsValidated.PlainCall:
                        foreach (var error in party.Validate(x.Party).Errors) ctx.AddFailure(error); // a new validation: it does not know the state
                        break;
                    case HowTheChildIsValidated.Separately:
                        if (!ctx.ValidateChildSeparately(party, x.Party).IsValid) ctx.AddFailure("the party is not valid (Coexistence35to30)");
                        break;
                }
            });
        }
    }

    [Theory]
    [InlineData(HowTheChildIsValidated.ValidateChild, true)]  // the state reaches the child
    [InlineData(HowTheChildIsValidated.Separately, true)]     // the state reaches the child, which is judged on its own
    [InlineData(HowTheChildIsValidated.PlainCall, false)]     // the default applies, silently
    public void TheHelpers_KeepTheStateThatAPlainCallLoses(HowTheChildIsValidated how, bool refused)
    {
        var sut = new RuleByHandValidator(how);
        var context = new ValidationContext<IChannel>(new Channel(false, Party("a//b"))).UseIsoContext(CoexistenceOn);

        Assert.Equal(refused, sut.Validate(context).Errors.Any(e => e.ErrorMessage.Contains("Coexistence35to30")));
    }

    [Theory]
    [InlineData(HowTheChildIsValidated.ValidateChild)]
    [InlineData(HowTheChildIsValidated.Separately)]
    public void TheHelpers_SeeTheScopeOfTheContainer(HowTheChildIsValidated how)
    {
        var scoped = new ScopedChannelValidator(new RuleByHandValidator(how));

        Assert.Contains(scoped.Validate(new Channel(true, Party("a//b"))).Errors, e => e.ErrorMessage.Contains("Coexistence35to30"));
        Assert.DoesNotContain(scoped.Validate(new Channel(false, Party("a//b"))).Errors, e => e.ErrorMessage.Contains("Coexistence35to30"));
    }

    // A container that switches the state on for a legacy channel, and a rule by hand below it.
    private sealed class ScopedChannelValidator : AbstractValidator<IChannel>
    {
        public ScopedChannelValidator(IValidator<IChannel> rulesByHand) => Include(rulesByHand);

        protected override bool PreValidate(ValidationContext<IChannel> context, FluentValidation.Results.ValidationResult result)
        {
            if (context.InstanceToValidate.LegacyChannel) ((IValidationContext)context).SetIsoScope(iso => iso with { Iso15022CoexistenceEnabled = () => true });
            return true;
        }
    }

    [Fact]
    public void TheScopeStartsFromTheStateOfTheCaller()
    {
        var batch = new Batch([new Channel(false, Party("a//b")), new Channel(true, Party("a//b"))]);
        var context = new ValidationContext<IBatch>(batch).UseIsoContext(CoexistenceOn);

        var errors = new BatchValidator().Validate(context).Errors.Where(e => e.ErrorMessage.Contains("Coexistence35to30")).Select(e => e.PropertyName).ToList();

        Assert.Equal(2, errors.Count); // on for the caller, so on for both
    }

    [Fact]
    public void TheStateStaysExtensible_ItIsNotSealed()
    {
        // an application derives from the state for what only its own rules read; sealing it would take that away
        Assert.False(typeof(IsoValidationContext).IsSealed);
        Assert.False(typeof(MisplacedValueCandidate).IsSealed);
    }
}
