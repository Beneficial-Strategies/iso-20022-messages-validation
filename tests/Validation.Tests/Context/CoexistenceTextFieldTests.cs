// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.Messages.Validation.Components;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary><c>Coexistence35to30TextFieldRule</c>: during the coexistence with ISO 15022 a field of 35 characters is at most 30, and does not start or end with a slash or contain two slashes in a row.</summary>
public class CoexistenceTextFieldTests
{
    private static readonly string Thirty = new('a', 30);
    private static readonly string ThirtyOne = new('a', 31);

    private static Max35Text? Text(string? text) => text is null ? (Max35Text?)null : new Max35Text(text);

    private static IGenericIdentification21 Generic(string? identification) =>
        IsoDataFactory.With(IsoSample.Minimal<IGenericIdentification21>(), b => b.Set(x => x.Identification).To(Text(identification)));

    private static ISafekeepingPlaceTypeAndText3 Place(string? identification) =>
        IsoDataFactory.With(IsoSample.Minimal<ISafekeepingPlaceTypeAndText3>(), b => b.Set(x => x.Identification).To(Text(identification)));

    private static ISecuritiesCertificate1 Certificate(string number) =>
        IsoDataFactory.With(IsoSample.Minimal<ISecuritiesCertificate1>(), b => b.Set(x => x.Number).To(number));

    private static FluentValidation.Results.ValidationFailure? Refusal(FluentValidation.Results.ValidationResult result) =>
        result.Errors.SingleOrDefault(e => e.ErrorCode == "Coexistence35to30TextFieldRule");

    private static readonly IsoValidationContext On = IsoValidationContext.Default.WithCoexistence(true);

    [Theory]
    [InlineData("a//b", "contains two consecutive slashes")]
    [InlineData("/starts", "starts or ends with a slash")]
    [InlineData("ends/", "starts or ends with a slash")]
    public void AGenericIdentification_NamesTheFieldAndWhatIsWrong(string text, string problem)
    {
        var refusal = Refusal(new GenericIdentification21Validator().ValidateWith(Generic(text), On));

        Assert.NotNull(refusal);
        Assert.Equal("Identification", refusal!.PropertyName);
        Assert.Contains(problem, refusal.ErrorMessage);
        Assert.DoesNotContain(text, refusal.ErrorMessage.Replace("(Coexistence35to30TextFieldRule)", ""));   // the text of the field is not repeated
    }

    [Fact]
    public void ThirtyCharactersAreEnough_ThirtyOneAreNot()
    {
        var sut = new GenericIdentification21Validator();

        Assert.Null(Refusal(sut.ValidateWith(Generic(Thirty), On)));
        Assert.Contains("longer than 30 characters", Refusal(sut.ValidateWith(Generic(ThirtyOne), On))!.ErrorMessage);
    }

    [Fact]
    public void AnAbsentOptionalField_IsNotRefused() =>
        Assert.Null(Refusal(new GenericIdentification21Validator().ValidateWith(Generic(null), On)));

    [Fact]
    public void WhenTheCoexistenceIsNotInForce_NothingIsChecked()
    {
        Assert.Null(Refusal(new GenericIdentification21Validator().Validate(Generic("a//b"))));
        Assert.Null(Refusal(new SafekeepingPlaceTypeAndText3Validator().Validate(Place(ThirtyOne))));
        Assert.Null(Refusal(new SecuritiesCertificate1Validator().Validate(Certificate("/x/"))));
    }

    [Fact]
    public void TheOtherTypesThatCarryTheText()
    {
        Assert.Equal("Identification", Refusal(new SafekeepingPlaceTypeAndText3Validator().ValidateWith(Place("a//b"), On))!.PropertyName);
        Assert.Equal("Number", Refusal(new SecuritiesCertificate1Validator().ValidateWith(Certificate(ThirtyOne), On))!.PropertyName);
        Assert.Null(Refusal(new SecuritiesCertificate1Validator().ValidateWith(Certificate(Thirty), On)));
    }
}
