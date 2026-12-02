// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Framework;
using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.seev;
using Microsoft.Extensions.DependencyInjection;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// <c>IsoValidationContext.UpdateContextForMessage</c>: the validator of every message gives the application its say first, with the state as it stands and the message, and the
/// state it returns is the one the rules of that message read. The updaters added with <c>WithMessageUpdater</c> run in the order they were added.
/// </summary>
public class MessageUpdaterTests
{
    // The identification of the message tells the updater who sent it (in a real application it would look the sender up); a message with a brace is refused by the coexistence rule
    // of the character set, which is checked only when the state says the coexistence is on.
    private static ICorporateActionCancellationAdviceV01 From(string sender)
    {
        var sample = IsoSample.Minimal<ICorporateActionCancellationAdviceV01>();
        var document = IsoDataFactory.With(sample.Identification, d => d.Set(x => x.Identification).To(sender + "{1}"));
        return IsoDataFactory.With(sample, b => b.Set(x => x.Identification).To(document));
    }

    private static string SenderOf(IOuterRecord message) => ((ICorporateActionCancellationAdviceV01)message).Identification.Identification.ToString()![..4];

    private static IsoValidationContext Acme { get; } = IsoValidationContext.Default.WithMessageUpdater((iso, message) => SenderOf(message) == "ACME" ? iso.WithCoexistence(true) : iso);

    private static bool Refused(IsoValidationContext state, string sender) =>
        new CorporateActionCancellationAdviceV01Validator().ValidateWith(From(sender), state).Errors.Any(e => e.ErrorCode == "CoexistenceCharacterSetXRule");

    [Fact]
    public void WithoutAnUpdater_TheStateIsWhatTheCallerGave()
    {
        Assert.False(Refused(IsoValidationContext.Default, "ACME"));
        Assert.True(Refused(IsoValidationContext.Default.WithCoexistence(true), "ACME"));
    }

    [Fact]
    public void TheUpdaterSeesTheMessage_AndChangesTheStateForThatMessageOnly()
    {
        Assert.True(Refused(Acme, "ACME"));     // a counterparty that agreed the coexistence
        Assert.False(Refused(Acme, "OTHR"));    // one that did not: the same state, another message
    }

    [Fact]
    public void TheUpdatersRunInTheOrderTheyWereAdded_EachSeeingWhatTheOneBeforeReturned()
    {
        var state = new Trail()
            .WithMessageUpdater((iso, _) => (Trail)iso with { Steps = ((Trail)iso).Steps + "A" })
            .WithMessageUpdater((iso, _) => (Trail)iso with { Steps = ((Trail)iso).Steps + "B" })
            .WithMessageUpdater((iso, _) => (Trail)iso with { Steps = ((Trail)iso).Steps + "C" });

        Assert.Equal("ABC", ((Trail)state.UpdateContextForMessage(state, From("ACME"))).Steps);
    }

    [Fact]
    public void ANullResult_MeansNoChange()
    {
        var state = IsoValidationContext.Default.WithMessageUpdater((_, _) => null).WithMessageUpdater((iso, _) => iso.WithCoexistence(true));

        Assert.True(state.UpdateContextForMessage(IsoValidationContext.Default, From("ACME")).CoexistenceCharacterSetXRule.Iso15022CoexistenceEnabled);
    }

    [Fact]
    public void TheStateOfTheCall_IsWhatTheUpdaterReceives_SoTheTransportCanTellItWhoIsWho()
    {
        // the sender and receiver are in the transport envelope, not in the message: the caller puts them in a derived state, and the updater reads them
        var state = new Party("ACME").WithMessageUpdater((iso, _) => ((Party)iso).Name == "ACME" ? iso.WithCoexistence(true) : iso);

        Assert.True(Refused(state, "ZZZZ"));
        Assert.False(Refused(new Party("OTHR").WithMessageUpdater((iso, _) => ((Party)iso).Name == "ACME" ? iso.WithCoexistence(true) : iso), "ZZZZ"));
    }

    [Fact]
    public void TheUpdaterIsCalledOnceForAValidation_ByTheValidatorOfTheMessage_NotByThoseOfItsParts()
    {
        var calls = 0;
        var state = IsoValidationContext.Default.WithMessageUpdater((iso, _) => { Interlocked.Increment(ref calls); return iso; });

        new CorporateActionCancellationAdviceV01Validator().ValidateWith(From("ACME"), state);

        Assert.Equal(1, calls);
    }

    [Fact]
    public void AnUpdaterThatFails_EndsTheValidation()
    {
        var state = IsoValidationContext.Default.WithMessageUpdater((_, _) => throw new InvalidOperationException("the agreements are not available"));

        Assert.Throws<InvalidOperationException>(() => new CorporateActionCancellationAdviceV01Validator().ValidateWith(From("ACME"), state));
    }

    [Fact]
    public void ValidationsOfDifferentMessages_AtTheSameTime_EachGetTheirOwnState()
    {
        var validator = new CorporateActionCancellationAdviceV01Validator();
        var wrong = Enumerable.Range(0, 2000).AsParallel().WithDegreeOfParallelism(8)
            .Count(i => i % 2 == 0 ? !Refused(Acme, "ACME") : Refused(Acme, "OTHR"));

        Assert.Equal(0, wrong);
    }

    [Fact]
    public void ConfiguredWithTheContainer_TheUpdatersAreAddedInTheOrderOfTheCalls_AndAppliedToTheRootValidator()
    {
        var services = new ServiceCollection();
        services.AddIso20022Validators(typeof(ICorporateActionCancellationAdviceV01));
        services.ConfigureIsoValidationContext(iso => iso.WithMessageUpdater((i, m) => SenderOf(m) == "ACME" ? i.WithCoexistence(true) : i));
        services.ConfigureIsoValidationContext(iso => iso.WithMessageUpdater((i, m) => SenderOf(m) == "BANK" ? i.WithCoexistence(true) : i));
        using var provider = services.BuildServiceProvider();
        var validator = provider.GetRequiredService<FluentValidation.IValidator<ICorporateActionCancellationAdviceV01>>();

        bool RefusedBy(string sender) => validator.Validate(From(sender)).Errors.Any(e => e.ErrorCode == "CoexistenceCharacterSetXRule");

        Assert.True(RefusedBy("ACME"));
        Assert.True(RefusedBy("BANK"));
        Assert.False(RefusedBy("OTHR"));
    }

    [Fact]
    public void WhatChangesWithTheClock_IsDecidedByTheUpdaterOfEachMessage_AtTheTimeOfThatMessage()
    {
        // a plain bool is fixed in the state; what changes over time (a partner moves to the new standard at a given date) is read by the updater, once for each message
        var movesAt = new DateTime(2027, 1, 1);
        var now = new DateTime(2026, 12, 31);
        var state = IsoValidationContext.Default.WithMessageUpdater((iso, _) => iso.WithCoexistence(now < movesAt));

        Assert.True(Refused(state, "ACME"));    // before the date the coexistence is in force with this partner
        now = new DateTime(2027, 1, 2);
        Assert.False(Refused(state, "ACME"));   // after it, it is not: the next message is validated with what the updater makes of it then
    }

    private sealed record Trail : IsoValidationContext
    {
        public string Steps { get; init; } = string.Empty;
    }

    private sealed record Party(string Name) : IsoValidationContext;
}
