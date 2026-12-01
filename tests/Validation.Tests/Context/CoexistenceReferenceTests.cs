// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.Messages.Validation.Components;
using BeneficialStrategies.Iso20022.seev;
using BeneficialStrategies.Iso20022.sese;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// <c>CoexistenceIdentificationRule</c>: during the coexistence with ISO 15022 the transaction and document identifications and references are at most 16
/// characters (the 15022 references are 16), do not start or end with a slash, and have no two slashes in a row. The fields are the names the maintainer
/// ruled on (issue 93), on the types that carry the rule, and a short list of exact <c>Type.Member</c> pairs below a message.
/// </summary>
public class CoexistenceReferenceTests
{
    private static readonly string Sixteen = new('a', 16);
    private static readonly string Seventeen = new('a', 17);
    private static readonly IsoValidationContext On = IsoValidationContext.Default.WithCoexistence(true);

    private static IIdentification11 Identification(string common, params string[] trades) =>
        IsoDataFactory.With(IsoSample.Minimal<IIdentification11>(), b => b
            .Set(x => x.CommonIdentification).To(new Max35Text(common))
            .Set(x => x.TradeIdentification).To(trades.Select(t => new Max35Text(t)).ToList()));

    private static ICorporateActionCancellationAdviceV01 MessageWithDocument(string documentIdentification)
    {
        var sample = IsoSample.Minimal<ICorporateActionCancellationAdviceV01>();
        var document = IsoDataFactory.With(sample.Identification, d => d.Set(x => x.Identification).To(new Max35Text(documentIdentification)));
        return IsoDataFactory.With(sample, b => b.Set(x => x.Identification).To(document));
    }

    private static List<FluentValidation.Results.ValidationFailure> Refusals(FluentValidation.Results.ValidationResult result) =>
        result.Errors.Where(e => e.ErrorCode == "CoexistenceIdentificationRule").ToList();

    [Theory]
    [InlineData("a//b", "contains two consecutive slashes")]
    [InlineData("/starts", "starts or ends with a slash")]
    [InlineData("ends/", "starts or ends with a slash")]
    public void AFieldOfTheType_IsRefusedAndNamed(string text, string problem)
    {
        var refusal = Assert.Single(Refusals(new Identification11Validator().ValidateWith(Identification(text), On)));

        Assert.Equal("CommonIdentification", refusal.PropertyName);
        Assert.Contains(problem, refusal.ErrorMessage);
    }

    [Fact]
    public void SixteenCharactersAreEnough_SeventeenAreNot()
    {
        var sut = new Identification11Validator();

        Assert.Empty(Refusals(sut.ValidateWith(Identification(Sixteen), On)));
        Assert.Contains("longer than 16 characters", Assert.Single(Refusals(sut.ValidateWith(Identification(Seventeen), On))).ErrorMessage);
    }

    [Fact]
    public void AnItemOfAListOfReferences_IsNamedByItsIndex()
    {
        var refusal = Assert.Single(Refusals(new Identification11Validator().ValidateWith(Identification("ok", "fine", Seventeen), On)));

        Assert.Equal("TradeIdentification[1]", refusal.PropertyName);
    }

    [Fact]
    public void WhenTheCoexistenceIsNotInForce_NothingIsChecked() =>
        Assert.Empty(Refusals(new Identification11Validator().Validate(Identification(Seventeen, Seventeen))));

    [Fact]
    public void TheIdentificationOfADocumentBelowAMessage_IsChecked()
    {
        var sut = new CorporateActionCancellationAdviceV01Validator();

        Assert.Empty(Refusals(sut.ValidateWith(MessageWithDocument(Sixteen), On)));
        var refusal = Assert.Single(Refusals(sut.ValidateWith(MessageWithDocument(Seventeen), On)));
        Assert.Equal("Identification.Identification", refusal.PropertyName);
    }

    [Fact]
    public void TheBareIdentificationOfAnAccount_IsNotAReferenceAndIsNotChecked()
    {
        // SafekeepingAccount.Identification is the account between the owner and the servicer: up to 35 characters, and not one of the references of the rule
        var sample = IsoSample.Minimal<ISecuritiesTransactionCancellationRequestV02>();
        var account = IsoDataFactory.With(sample.SafekeepingAccount, a => a.Set(x => x.Identification).To(new Max35Text(new string('b', 30))));
        var message = IsoDataFactory.With(sample, b => b.Set(x => x.SafekeepingAccount).To(account));

        Assert.Empty(Refusals(new SecuritiesTransactionCancellationRequestV02Validator().ValidateWith(message, On)));
    }
}
