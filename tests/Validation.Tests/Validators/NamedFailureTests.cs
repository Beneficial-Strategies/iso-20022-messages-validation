// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.camt;
using BeneficialStrategies.Iso20022.pacs;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// A generated rule names the field that is wrong: for a test about each item of a collection, the row (<c>CreditTransferTransactionInformation[2].InstructedAgent</c>),
/// so that a caller can find it in a message of thousands of transactions. The text carries no value of the message.
/// </summary>
public class NamedFailureTests(Xunit.Abstractions.ITestOutputHelper output)
{
    private static IFIToFICustomerCreditTransferV08 Message(params bool[] transactionHasInstructedAgent)
    {
        var sample = IsoSample.Minimal<IFIToFICustomerCreditTransferV08>();
        var agent = IsoSample.Minimal<IBranchAndFinancialInstitutionIdentification6>();
        var header = IsoDataFactory.With(sample.GroupHeader, g => g.Set(x => x.InstructedAgent).To(agent));
        var transaction = sample.CreditTransferTransactionInformation.First();
        var transactions = transactionHasInstructedAgent
            .Select(has => has ? IsoDataFactory.With(transaction, t => t.Set(x => x.InstructedAgent).To(agent)) : transaction)
            .ToList();
        return IsoDataFactory.With(sample, b => b.Set(x => x.GroupHeader).To(header).Set(x => x.CreditTransferTransactionInformation).To(transactions));
    }

    [Fact]
    public void EachTransactionThatBreaksTheRule_IsNamedByItsRow()
    {
        var result = new FIToFICustomerCreditTransferV08Validator().Validate(Message(true, false, true, false, true));
        var refusals = result.Errors.Where(e => e.ErrorCode == "InstructedAgentRule").ToList();
        foreach (var r in refusals) output.WriteLine(r.PropertyName + " | " + r.ErrorMessage);

        Assert.Equal(
            new[] { "CreditTransferTransactionInformation[0].InstructedAgent", "CreditTransferTransactionInformation[2].InstructedAgent", "CreditTransferTransactionInformation[4].InstructedAgent" },
            refusals.Select(r => r.PropertyName));
        Assert.All(refusals, r => Assert.EndsWith("must not be present when GroupHeader.InstructedAgent is present.", r.ErrorMessage));   // what to fix, and when
    }

    [Fact]
    public void TransactionsThatKeepTheRule_AreNotNamed()
    {
        var result = new FIToFICustomerCreditTransferV08Validator().Validate(Message(false, false));
        Assert.DoesNotContain(result.Errors, e => e.ErrorCode == "InstructedAgentRule");
    }

    [Fact]
    public void AFailureOfAComponent_NamesTheWholePath_NotOnlyThePartBelowItsParent()
    {
        var record = IsoDataFactory.Make<IChargesPerTypeRecord4>(b => b
            .Set(x => x.UnderlyingTransaction).To(IsoDataFactory.Make<ITransactionReferences7>())
            .Set(x => x.Amount).To(new ActiveCurrencyAndAmount { Currency = "USD", Amount = 10m }));
        var message = IsoDataFactory.Make<IChargesPerType4>(b => b
            .Set(x => x.Type).To(IsoDataFactory.Make<Choices.ChargeType3Choice.IProprietary>(b2 => b2.Set(x2 => x2.Identification).To("CHRG")))
            .Set(x => x.ChargesAccount).To(IsoDataFactory.Make<ICashAccount40>())   // neither Identification nor Proxy
            .Set(x => x.Record).To([record]));

        var refusal = new ChargesPerType4Validator().Validate(message).Errors.Single(e => e.ErrorCode == "IdentificationOrProxyPresenceRule");
        output.WriteLine(refusal.PropertyName + " | " + refusal.ErrorMessage);

        Assert.Equal("ChargesAccount.Identification", refusal.PropertyName);
        Assert.Contains("ChargesAccount.Identification: ", refusal.ErrorMessage);
    }

    [Fact]
    public void ACollectionInACollection_NamesBothRows()
    {
        var theCase = IsoSample.Minimal<ICase5>();
        var transaction = IsoSample.Minimal<IPaymentTransaction137>();
        var underlying = IsoDataFactory.With(IsoSample.Minimal<IUnderlyingTransaction28>(), u => u
            .Set(x => x.TransactionInformation).To(new List<IPaymentTransaction137> { transaction, IsoDataFactory.With(transaction, t => t.Set(x => x.Case).To(theCase)) }));
        var message = IsoDataFactory.With(IsoSample.Minimal<IFIToFIPaymentCancellationRequestV10>(), m => m
            .Set(x => x.Case).To(theCase)
            .Set(x => x.Underlying).To(new List<IUnderlyingTransaction28> { underlying }));

        var refusal = Assert.Single(new FIToFIPaymentCancellationRequestV10Validator().Validate(message).Errors, e => e.ErrorCode == "MessageOrTransactionCaseRule");
        output.WriteLine(refusal.PropertyName + " | " + refusal.ErrorMessage);

        Assert.Equal("Underlying[0].TransactionInformation[1].Case", refusal.PropertyName);
    }

    [Fact]
    public void ARowInAnotherCurrencyThanTheTotal_IsNamedByItsRow()
    {
        var sample = IsoSample.Minimal<IFIToFICustomerCreditTransferV08>();
        var header = IsoDataFactory.With(sample.GroupHeader, g => g.Set(x => x.TotalInterbankSettlementAmount).To(new ActiveCurrencyAndAmount { Currency = "EUR", Amount = 40m }));
        var transaction = sample.CreditTransferTransactionInformation.First();
        IFIToFICustomerCreditTransferV08 Make(params string[] currencies) => IsoDataFactory.With(sample, b => b
            .Set(x => x.GroupHeader).To(header)
            .Set(x => x.CreditTransferTransactionInformation).To(currencies
                .Select(c => IsoDataFactory.With(transaction, t => t.Set(x => x.InterbankSettlementAmount).To(new ActiveCurrencyAndAmount { Currency = c, Amount = 10m })))
                .ToList()));

        var refusals = new FIToFICustomerCreditTransferV08Validator().Validate(Make("EUR", "USD", "EUR", "GBP")).Errors
            .Where(e => e.ErrorCode == "TotalInterbankSettlementAmountRule").ToList();
        foreach (var r in refusals) output.WriteLine(r.PropertyName + " | " + r.ErrorMessage);

        Assert.Equal(
            new[] { "CreditTransferTransactionInformation[1].InterbankSettlementAmount.Currency", "CreditTransferTransactionInformation[3].InterbankSettlementAmount.Currency" },
            refusals.Select(r => r.PropertyName));
        Assert.All(refusals, r => Assert.EndsWith("must equal GroupHeader.TotalInterbankSettlementAmount.Currency when GroupHeader.TotalInterbankSettlementAmount is present.", r.ErrorMessage));
        Assert.Empty(new FIToFICustomerCreditTransferV08Validator().Validate(Make("EUR", "EUR")).Errors.Where(e => e.ErrorCode == "TotalInterbankSettlementAmountRule"));
    }
}
