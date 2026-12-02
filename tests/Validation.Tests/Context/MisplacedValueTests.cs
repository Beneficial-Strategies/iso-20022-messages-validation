// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.Messages.Validation.Components;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// The rules that say an <c>Additional…</c> free text "must not contain information that can be provided in a structured field": a value in the text that looks like the value of a
/// field next to it (a BIC, an IBAN, an LEI, an ISIN) is a warning that says where in the text it is and where it belongs, and never what it is. A caller can switch it off by type
/// of value or by place.
/// </summary>
public class MisplacedValueTests(Xunit.Abstractions.ITestOutputHelper output)
{
    // TransactionDetails6 has a free text, TransactionAdditionalDetails, and a sibling of a BIC type, PlaceOfClearing.
    private static ITransactionDetails6 WithText(string text) =>
        IsoDataFactory.With(IsoSample.Minimal<ITransactionDetails6>(), b => b.Set(x => x.TransactionAdditionalDetails).To(new Max350Text(text)));

    private static List<FluentValidation.Results.ValidationFailure> Warnings(string text, IsoValidationContext? state = null) =>
        new TransactionDetails6Validator().ValidateWith(WithText(text), state ?? IsoValidationContext.Default).Errors.Where(e => e.ErrorCode == "AdditionalDetailsRule").ToList();

    [Fact]
    public void ABicThatIsTheWholeText_IsAWarning_NamingWhereItIs_AndWhereItBelongs()
    {
        var warning = Assert.Single(Warnings("DEUTDEFF"));
        output.WriteLine(warning.PropertyName + " | " + warning.ErrorMessage);

        Assert.Equal(FluentValidation.Severity.Warning, warning.Severity);
        Assert.Equal("TransactionAdditionalDetails", warning.PropertyName);
        Assert.Contains("characters 1-8 seem to be a AnyBICIdentifier; the value belongs in PlaceOfClearing", warning.ErrorMessage);
        Assert.DoesNotContain("DEUTDEFF", warning.ErrorMessage);   // the value is not echoed
    }

    [Fact]
    public void AnUppercaseNarrative_IsNotTakenForBics_BecauseEveryUppercaseWordOfEightOrElevenLettersHasTheirShape()
    {
        Assert.Empty(Warnings("SETTLEMENT INSTRUCTION TRANSACTION REQUESTED BY BENEFICIARY, PAYMENTS CANCELLED"));
        Assert.Empty(Warnings("PLEASE USE DEUTDEFF FOR THIS"));   // a BIC among words is not taken: it has no check digit
    }

    [Fact]
    public void ACallerCanSwitchOffAType_OrAPlace()
    {
        Assert.Empty(Warnings("DEUTDEFF", IsoValidationContext.Default.WithMisplacedValueFilter(c => c.SimpleType != "AnyBICIdentifier")));
        Assert.Empty(Warnings("DEUTDEFF", IsoValidationContext.Default.WithMisplacedValueFilter(c => c.AdditionalProperty != "TransactionAdditionalDetails")));
        Assert.Empty(Warnings("DEUTDEFF", IsoValidationContext.Default.WithMisplacedValueFilter(_ => false)));
    }

    [Fact]
    public void AnAbsentText_OrOneWithNoIdentifier_HasNothingToReport()
    {
        Assert.Empty(new TransactionDetails6Validator().ValidateWith(IsoSample.Minimal<ITransactionDetails6>(), IsoValidationContext.Default).Errors.Where(e => e.ErrorCode == "AdditionalDetailsRule"));
        Assert.Empty(Warnings("a note for the receiver"));
    }

    // The identifiers with a check digit are found among words: an IBAN, an LEI, an ISIN. PartyIdentificationAndAccount171 has an LEI next to a free text (AdditionalInformation).
    private static IEnumerable<CoexistenceChecks.TextFieldFinding> Findings(string narrative, MisplacedValueRuleSettings? settings = null)
    {
        var party = IsoDataFactory.With(IsoSample.Minimal<IPartyIdentificationAndAccount171>(), b => b
            .Set(x => x.AdditionalInformation).To(IsoDataFactory.With(IsoSample.Minimal<IPartyTextInformation2>(), t => t.Set(x => x.DeclarationDetails).To(new Max350Text(narrative)))));
        return MisplacedValueChecks.AdditionalTextsHoldAStructuredValue(party, settings ?? IsoValidationContext.Default.AdditionalDetailsRule, "AdditionalInformation").ToList();
    }

    [Fact]
    public void AnLeiAmongWords_IsFound_AndAnInvalidOneIsNot()
    {
        var found = Assert.Single(Findings("LEI OF THE PARTY IS 5493001KJTIIGC8Y1R12 PLEASE NOTE"));
        Assert.Contains("seem to be a LEIIdentifier", found.Detail);
        Assert.Equal("LEI", found.Related);

        Assert.Empty(Findings("LEI OF THE PARTY IS 5493001KJTIIGC8Y1R13 PLEASE NOTE"));   // the check digits do not hold
    }
}
