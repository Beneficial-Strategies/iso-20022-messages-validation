// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.Messages.Validation.Components;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// A rule that says "only a single occurrence of A or B or C may be present" in a collection is read as <c>AtMostOne</c>: the occurrences that are one of the named
/// alternatives are counted, the others are not limited, and each occurrence after the first is a failure that names its own row and the first one.
/// </summary>
public class AtMostOneRuleTests(Xunit.Abstractions.ITestOutputHelper output)
{
    private static Choices.IRateAndAmountFormat41Choice Variant<T>() where T : class, Choices.IRateAndAmountFormat41Choice => IsoSample.Minimal<T>();

    private static List<FluentValidation.Results.ValidationFailure> Withholding(params Choices.IRateAndAmountFormat41Choice[] items)
    {
        var message = IsoDataFactory.With(IsoSample.Minimal<ICorporateActionRate100>(), b => b.Set(x => x.WithholdingTaxRate).To(items.ToList()));
        return new CorporateActionRate100Validator().Validate(message).Errors.Where(e => e.ErrorCode == "WithholdingTaxRate2Rule").ToList();
    }

    [Fact]
    public void EachOccurrenceOfTheNamedAlternativesAfterTheFirst_NamesItsRowAndTheFirst()
    {
        var refusals = Withholding(
            Variant<Choices.RateAndAmountFormat41Choice.IAmount>(),
            Variant<Choices.RateAndAmountFormat41Choice.IRateTypeAndRate>(),
            Variant<Choices.RateAndAmountFormat41Choice.IRate>(),
            Variant<Choices.RateAndAmountFormat41Choice.IAmount>());
        foreach (var r in refusals) output.WriteLine(r.ErrorMessage);

        Assert.Equal(new[] { "WithholdingTaxRate[2].Rate", "WithholdingTaxRate[3].Amount" }, refusals.Select(r => r.PropertyName));
        Assert.All(refusals, r => Assert.Contains("the first is WithholdingTaxRate[0].Amount", r.ErrorMessage));
    }

    [Fact]
    public void TheOtherAlternative_IsNotLimited()
    {
        Assert.Empty(Withholding(
            Variant<Choices.RateAndAmountFormat41Choice.IRateTypeAndRate>(),
            Variant<Choices.RateAndAmountFormat41Choice.IRateTypeAndRate>(),
            Variant<Choices.RateAndAmountFormat41Choice.IAmount>()));
    }

    private static IHoldingBalance9 Balance(SecuritiesEntryType2Code type) =>
        IsoDataFactory.With(IsoSample.Minimal<IHoldingBalance9>(), b => b.Set(x => x.BalanceType).To(type));

    private static List<FluentValidation.Results.ValidationFailure> Eligible(params SecuritiesEntryType2Code[] types)
    {
        var message = IsoDataFactory.With(IsoSample.Minimal<IEligiblePosition10>(), b => b.Set(x => x.HoldingBalance).To(types.Select(Balance).ToList()));
        return new EligiblePosition10Validator().Validate(message).Errors.Where(e => e.ErrorCode == "HoldingBalanceTypeRule").ToList();
    }

    [Fact]
    public void ABalanceTypeThatIsACodeOfTheRule_IsCountedAmongTheOccurrencesThatHaveIt()
    {
        var refusals = Eligible(SecuritiesEntryType2Code.Eligible, SecuritiesEntryType2Code.Blocked, SecuritiesEntryType2Code.Eligible);
        foreach (var r in refusals) output.WriteLine(r.ErrorMessage);

        var refusal = Assert.Single(refusals);
        Assert.Equal("HoldingBalance[2].BalanceType", refusal.PropertyName);
        Assert.Contains("the first is HoldingBalance[0].BalanceType", refusal.ErrorMessage);
    }

    [Fact]
    public void OneEligibleBalance_IsAccepted()
    {
        Assert.Empty(Eligible(SecuritiesEntryType2Code.Eligible, SecuritiesEntryType2Code.Blocked));
    }

    // ── what "the same occurrence" is: the state of the validation says (IsoValidationContext.OccurrenceKey) ───────────────────────────────────────────

    private static List<FluentValidation.Results.ValidationFailure> WithholdingWith(IsoValidationContext state, params Choices.IRateAndAmountFormat41Choice[] items)
    {
        var message = IsoDataFactory.With(IsoSample.Minimal<ICorporateActionRate100>(), b => b.Set(x => x.WithholdingTaxRate).To(items.ToList()));
        return new CorporateActionRate100Validator().ValidateWith(message, state).Errors.Where(e => e.ErrorCode == "WithholdingTaxRate2Rule").ToList();
    }

    [Fact]
    public void ByDefault_EveryItemIsAnOccurrenceOfItsOwn_SoTwoAmountsAreTwoOccurrences()
    {
        var amount = Variant<Choices.RateAndAmountFormat41Choice.IAmount>();

        Assert.Single(WithholdingWith(IsoValidationContext.Default, amount, amount));   // the very same item twice is still two occurrences
    }

    [Fact]
    public void ACallerCanSayWhichItemsAreTheSameOccurrence_AndThenTheyAreNotCountedTwice()
    {
        var amount = Variant<Choices.RateAndAmountFormat41Choice.IAmount>();
        var rate = Variant<Choices.RateAndAmountFormat41Choice.IRate>();
        // for this rule an amount is one kind of occurrence and a rate another; every other rule keeps the default (each item its own)
        var sameKind = IsoValidationContext.Default.WithOccurrenceKey(c =>
            c.Rule == "WithholdingTaxRate2Rule" && c.Kind == OccurrenceKind.Occurrence
                ? (c.Item is Choices.RateAndAmountFormat41Choice.IAmount ? "amount" : c.Item is Choices.RateAndAmountFormat41Choice.IRate ? "rate" : "other")
                : new object());

        Assert.Empty(WithholdingWith(sameKind, amount, amount));           // two amounts: one occurrence, by the caller's key
        Assert.Single(WithholdingWith(sameKind, amount, rate));            // an amount and a rate are not
    }

    [Fact]
    public void TheKeyIsAskedWithTheRuleTheCollectionAndTheItem()
    {
        var asked = new List<OccurrenceCandidate>();
        var state = IsoValidationContext.Default.WithOccurrenceKey(c => { asked.Add(c); return new object(); });

        WithholdingWith(state, Variant<Choices.RateAndAmountFormat41Choice.IAmount>(), Variant<Choices.RateAndAmountFormat41Choice.IRate>());

        asked = asked.Where(c => c.Rule == "WithholdingTaxRate2Rule").ToList();   // the other rate rules of the type ask about their own collections
        Assert.All(asked, c => Assert.Equal("WithholdingTaxRate2Rule", c.Rule));
        Assert.All(asked, c => Assert.Equal("WithholdingTaxRate", c.Collection));
        Assert.All(asked, c => Assert.Equal(OccurrenceKind.Occurrence, c.Kind));
        Assert.Equal(2, asked.Count);
    }
}
