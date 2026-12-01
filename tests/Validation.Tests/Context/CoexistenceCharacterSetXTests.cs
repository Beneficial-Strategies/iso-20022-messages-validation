// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Choices.Counterparty3Choice;
using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.seev;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// <c>CoexistenceCharacterSetXRule</c>: during the coexistence with ISO 15022 every text field of a message uses only the characters of the ISO 15022 character
/// set X. The set is the one the text means (issue 94), not the one it lists: it has digits and the space, and not the braces.
/// </summary>
public class CoexistenceCharacterSetXTests
{
    private static ICorporateActionCancellationAdviceV01 MessageWithIdentification(string identification)
    {
        var sample = IsoSample.Minimal<ICorporateActionCancellationAdviceV01>();
        var document = IsoDataFactory.With(sample.Identification, d => d.Set(x => x.Identification).To(identification));
        return IsoDataFactory.With(sample, b => b.Set(x => x.Identification).To(document));
    }

    private static IBuyer BuyerWith(string alternateIdentification) =>
        IsoDataFactory.With(IsoSample.Minimal<IBuyer>(), b => b
            .Set(x => x.AlternateIdentification).To(IsoDataFactory.With(IsoSample.Minimal<IAlternatePartyIdentification2>(), p => p
                .Set(x => x.AlternateIdentification).To(alternateIdentification))));

    [Theory]
    [InlineData("ABC-1234", true)]
    [InlineData("abc xyz 0123456789", true)]                  // the digits and the space: the text lists neither, and every message has them
    [InlineData("/ - ? : ( ) . , ' +", true)]
    [InlineData("two\r\nlines", true)]
    [InlineData("curly {braces}", false)]                     // not in the ISO 15022 set X, though the text lists them
    [InlineData("a_b", false)]
    [InlineData("é", false)]
    [InlineData("a‘b", false)]                                // the typographic apostrophe of the text is not the ASCII one
    [InlineData("tab\there", false)]
    public void TheCharactersOfTheSet(string text, bool inTheSet) =>
        Assert.Equal(inTheSet, !CoexistenceChecks.AllTextFieldsInCharacterSetX(BuyerWith(text)).Any());

    [Fact]
    public void AFindingNamesTheFieldAndTheCharacters_NotTheText()
    {
        var finding = Assert.Single(CoexistenceChecks.AllTextFieldsInCharacterSetX(BuyerWith("bad{x}é")));

        Assert.Equal("AlternateIdentification.AlternateIdentification", finding.Property);
        Assert.Contains("'{'", finding.Detail);
        Assert.Contains("'}'", finding.Detail);
        Assert.Contains("U+00E9", finding.Detail);
        Assert.DoesNotContain("bad", finding.Detail);
    }

    [Fact]
    public void AnExceptedPathIsLeftOut()
    {
        var buyer = BuyerWith("bad{");

        Assert.NotEmpty(CoexistenceChecks.AllTextFieldsInCharacterSetX(buyer));
        Assert.Empty(CoexistenceChecks.AllTextFieldsInCharacterSetX(buyer, "AlternateIdentification/AlternateIdentification"));
        Assert.NotEmpty(CoexistenceChecks.AllTextFieldsInCharacterSetX(buyer, "Identification/AlternateIdentification"));
    }

    [Fact]
    public void ATextHeldAsAPlainString_IsATextField_AndAnItemOfAListIsNamedByItsIndex()
    {
        // UpdatedAdditionalInformation2.AdditionalInformation is a list of plain strings that the model marks as Max8000Text
        var info = IsoDataFactory.With(IsoSample.Minimal<IUpdatedAdditionalInformation2>(), b => b.Set(x => x.AdditionalInformation).To(["fine", "not {fine}"]));

        Assert.Equal("AdditionalInformation[1]", Assert.Single(CoexistenceChecks.AllTextFieldsInCharacterSetX(info)).Property);
        Assert.Empty(CoexistenceChecks.AllTextFieldsInCharacterSetX(info, "AdditionalInformation"));
    }

    [Fact]
    public void ARuleOfAMessage_IsCheckedOnlyWhenTheCoexistenceIsInForce_AndNamesTheField()
    {
        var sut = new CorporateActionCancellationAdviceV01Validator();
        var bad = MessageWithIdentification("bad{");
        var good = MessageWithIdentification("GOOD 123");
        var on = IsoValidationContext.Default.WithCoexistence(true);

        Assert.DoesNotContain(sut.ValidateWith(bad, IsoValidationContext.Default).Errors, e => e.ErrorCode == "CoexistenceCharacterSetXRule"); // off by default
        Assert.DoesNotContain(sut.ValidateWith(good, on).Errors, e => e.ErrorCode == "CoexistenceCharacterSetXRule");

        var error = Assert.Single(sut.ValidateWith(bad, on).Errors, e => e.ErrorCode == "CoexistenceCharacterSetXRule");
        Assert.Equal("Identification.Identification", error.PropertyName);
        Assert.Contains("(CoexistenceCharacterSetXRule)", error.ErrorMessage);
        Assert.Contains("'{'", error.ErrorMessage);
        Assert.DoesNotContain("bad", error.ErrorMessage.Replace("badge", ""));   // the text of the field is not echoed
    }
}
