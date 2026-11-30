// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using BeneficialStrategies.Iso20022.Messages.Samples;

namespace BeneficialStrategies.Iso20022.Messages.SamplesTests;

/// <summary>
/// The validators are the judge of the generated samples: the object <see cref="IsoSample.Minimal{T}"/> makes from an interface must pass the
/// validator of that interface. A rule the shape of the interface cannot say (one of two optional members must be present, a list of at least
/// two) refuses the generated object; each such interface is listed below with the rule, until a named sample is written for it.
/// A new rule that breaks a generated sample fails this test.
/// </summary>
public class GeneratedSamplesAreValidTests
{
    /// <summary>The interfaces whose generated <c>Minimal</c> the validator refuses, and the rule that does.</summary>
    private static readonly Dictionary<string, string> KnownRefusals = new(StringComparer.Ordinal)
    {
        ["IAccountAndBalance47"] = "SafekeepingAccountOrBlockChainAddress1Rule",
        ["IAccountNotification10"] = "MandatoryDebtorRule",
        ["IAccountNotification13"] = "MandatoryDebtorRule",
        ["IAccountNotification16"] = "MandatoryDebtorRule",
        ["IAccountNotification18"] = "MandatoryDebtorRule",
        ["IAccountNotification23"] = "MandatoryDebtorRule",
        ["IAccountNotification26"] = "MandatoryDebtorRule",
        ["IAccountNotification4"] = "MandatoryDebtorRule",
        ["IAccountNotification6"] = "MandatoryDebtorRule",
        ["IAdditionalDateTime1"] = "AdditionalDateTimePresenceRule",
        ["ICreditTransferTransaction19"] = "ChargesInformationAndInstructedAmountRule",
        ["ICreditTransferTransaction2"] = "ChargesInformationAndInstructedAmountRule",
        ["ICreditTransferTransaction25"] = "ChargesInformationAndInstructedAmountRule",
        ["ICreditTransferTransaction30"] = "ChargesInformationAndInstructedAmountRule",
        ["ICreditTransferTransaction36"] = "TransactionIdentificationPresenceRule",
        ["ICreditTransferTransaction38"] = "TransactionIdentificationPresenceRule",
        ["ICreditTransferTransaction39"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["ICreditTransferTransaction43"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["ICreditTransferTransaction44"] = "TransactionIdentificationPresenceRule",
        ["ICreditTransferTransaction47"] = "TransactionIdentificationPresenceRule",
        ["ICreditTransferTransaction50"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["ICreditTransferTransaction53"] = "TransactionIdentificationPresenceRule",
        ["ICreditTransferTransaction56"] = "TransactionIdentificationPresenceRule",
        ["ICreditTransferTransaction58"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["ICreditTransferTransaction62"] = "TransactionIdentificationPresenceRule",
        ["ICreditTransferTransaction64"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["ICreditTransferTransaction66"] = "TransactionIdentificationPresenceRule",
        ["ICreditTransferTransaction67"] = "TransactionIdentificationPresenceRule",
        ["ICreditTransferTransaction69"] = "TransactionIdentificationPresenceRule",
        ["ICreditTransferTransaction7"] = "ChargesInformationAndInstructedAmountRule",
        ["ICreditTransferTransaction70"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["ICreditTransferTransaction73"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["ICreditTransferTransaction79"] = "TransactionIdentificationPresenceRule",
        ["ICreditTransferTransaction80"] = "TransactionIdentificationPresenceRule",
        ["ICreditTransferTransaction82"] = "TransactionIdentificationPresenceRule",
        ["ICreditTransferTransactionInformation11"] = "ChargesInformationAndInstructedAmountRule",
        ["ICreditTransferTransactionInformation2"] = "ChargesInformationAndInstructedAmountRule",
        ["ICreditorPaymentActivationRequestV01"] = "CreditorAgentRule",
        ["ICreditorPaymentActivationRequestV02"] = "CreditorAgentRule",
        ["ICreditorPaymentActivationRequestV03"] = "CreditorAgentRule",
        ["ICreditorPaymentActivationRequestV04"] = "CreditorAgentRule",
        ["ICreditorPaymentActivationRequestV05"] = "CreditorAgentRule",
        ["ICreditorPaymentActivationRequestV06"] = "CreditorAgentRule",
        ["ICreditorPaymentActivationRequestV07"] = "CreditorAgentRule",
        ["ICreditorPaymentActivationRequestV08"] = "CreditorAgentRule",
        ["ICreditorPaymentActivationRequestV09"] = "CreditorAgentRule",
        ["ICreditorPaymentActivationRequestV10"] = "CreditorAgentRule",
        ["ICreditorPaymentActivationRequestV11"] = "CreditorAgentRule",
        ["ICreditorPaymentActivationRequestV12"] = "CreditorAgentRule",
        ["IDirectDebitTransactionInformation10"] = "ChargesInformationAndInstructedAmountRule",
        ["IDirectDebitTransactionInformation12"] = "ChargesInformationAndInstructedAmountRule",
        ["IDirectDebitTransactionInformation14"] = "ChargesInformationAndInstructedAmountRule",
        ["IDirectDebitTransactionInformation17"] = "ChargesInformationAndInstructedAmountRule",
        ["IDirectDebitTransactionInformation2"] = "ChargesInformationAndInstructedAmountRule",
        ["IDirectDebitTransactionInformation20"] = "ChargesInformationAndInstructedAmountRule",
        ["IDirectDebitTransactionInformation21"] = "ChargesInformationAndInstructedAmountRule",
        ["IDirectDebitTransactionInformation24"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["IDirectDebitTransactionInformation25"] = "TransactionIdentificationPresenceRule",
        ["IDirectDebitTransactionInformation26"] = "TransactionIdentificationPresenceRule",
        ["IDirectDebitTransactionInformation27"] = "TransactionIdentificationPresenceRule",
        ["IDirectDebitTransactionInformation29"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["IDirectDebitTransactionInformation30"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["IDirectDebitTransactionInformation31"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["IDirectDebitTransactionInformation33"] = "TransactionIdentificationPresenceRule",
        ["IDirectDebitTransactionInformation35"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["IEstimatedFundCashForecast2"] = "ExceptionalCashFlowIndicatorRule",
        ["IFIToFICustomerCreditTransferV01"] = "ChargesInformationAndInstructedAmountRule, InterbankSettlementDateRule",
        ["IFIToFICustomerCreditTransferV02"] = "ChargesInformationAndInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFICustomerCreditTransferV03"] = "ChargesInformationAndInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFICustomerCreditTransferV04"] = "ChargesInformationAndInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFICustomerCreditTransferV05"] = "ChargesInformationAndInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFICustomerCreditTransferV06"] = "ChargesInformationAndInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFICustomerCreditTransferV07"] = "ChargesInformationAndInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFICustomerCreditTransferV08"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["IFIToFICustomerCreditTransferV09"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["IFIToFICustomerCreditTransferV10"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["IFIToFICustomerCreditTransferV11"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["IFIToFICustomerCreditTransferV12"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["IFIToFICustomerCreditTransferV13"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["IFIToFICustomerCreditTransferV14"] = "TransactionInterbankSettlementDateRule",
        ["IFIToFICustomerDirectDebitV01"] = "ChargesInformationAndInstructedAmountRule, InterbankSettlementDateRule",
        ["IFIToFICustomerDirectDebitV02"] = "ChargesInformationAndInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFICustomerDirectDebitV03"] = "ChargesInformationAndInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFICustomerDirectDebitV04"] = "ChargesInformationAndInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFICustomerDirectDebitV05"] = "ChargesInformationAndInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFICustomerDirectDebitV06"] = "ChargesInformationAndInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFICustomerDirectDebitV07"] = "ChargesInformationAndInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFICustomerDirectDebitV08"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["IFIToFICustomerDirectDebitV09"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["IFIToFICustomerDirectDebitV10"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["IFIToFICustomerDirectDebitV11"] = "TransactionIdentificationPresenceRule, ChargesInformationAndInstructedAmountRule",
        ["IFIToFICustomerDirectDebitV12"] = "TransactionInterbankSettlementDateRule",
        ["IFIToFIPaymentReversalV01"] = "ChargesInformationAndReversedInstructedAmountRule, InterbankSettlementDateRule",
        ["IFIToFIPaymentReversalV02"] = "ChargesInformationAndReversedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFIPaymentReversalV03"] = "ChargesInformationAndReversedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFIPaymentReversalV04"] = "ChargesInformationAndReversedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFIPaymentReversalV05"] = "ChargesInformationAndReversedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFIPaymentReversalV06"] = "ChargesInformationAndReversedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFIPaymentReversalV07"] = "ChargesInformationAndReversedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFIPaymentReversalV08"] = "ChargesInformationAndReversedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFIPaymentReversalV09"] = "ChargesInformationAndReversedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFIPaymentReversalV10"] = "ChargesInformationAndReversedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFIPaymentReversalV11"] = "ChargesInformationAndReversedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFIPaymentReversalV12"] = "ChargesInformationAndReversedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFIPaymentReversalV13"] = "ChargesInformationAndReversedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IFIToFIPaymentReversalV14"] = "TransactionInterbankSettlementDateRule",
        ["IFinancialInstitutionCreditTransferV01"] = "InterbankSettlementDateRule",
        ["IFinancialInstitutionCreditTransferV02"] = "TransactionInterbankSettlementDateRule",
        ["IFinancialInstitutionCreditTransferV03"] = "TransactionInterbankSettlementDateRule",
        ["IFinancialInstitutionCreditTransferV04"] = "TransactionInterbankSettlementDateRule",
        ["IFinancialInstitutionCreditTransferV05"] = "TransactionInterbankSettlementDateRule",
        ["IFinancialInstitutionCreditTransferV06"] = "TransactionInterbankSettlementDateRule",
        ["IFinancialInstitutionCreditTransferV07"] = "TransactionInterbankSettlementDateRule",
        ["IFinancialInstitutionCreditTransferV08"] = "TransactionIdentificationPresenceRule, TransactionInterbankSettlementDateRule",
        ["IFinancialInstitutionCreditTransferV09"] = "TransactionIdentificationPresenceRule, TransactionInterbankSettlementDateRule",
        ["IFinancialInstitutionCreditTransferV10"] = "TransactionIdentificationPresenceRule, TransactionInterbankSettlementDateRule",
        ["IFinancialInstitutionCreditTransferV11"] = "TransactionIdentificationPresenceRule, TransactionInterbankSettlementDateRule",
        ["IFinancialInstitutionCreditTransferV12"] = "TransactionIdentificationPresenceRule, TransactionInterbankSettlementDateRule",
        ["IFinancialInstitutionCreditTransferV13"] = "TransactionInterbankSettlementDateRule",
        ["IFinancialInstitutionDirectDebitV03"] = "TransactionIdentificationPresenceRule",
        ["IFinancialInstitutionDirectDebitV04"] = "TransactionIdentificationPresenceRule",
        ["IFinancialInstitutionDirectDebitV05"] = "TransactionIdentificationPresenceRule",
        ["IFinancialInstitutionDirectDebitV06"] = "TransactionIdentificationPresenceRule",
        ["IFundCashForecast2"] = "ExceptionalCashFlowIndicatorRule",
        ["IFundDetailedConfirmedCashForecastReport1"] = "ExceptionalCashFlowIndicatorRule",
        ["IIntraBalanceCancellation7"] = "CashAccountRule, CashAccountOwnerRule",
        ["IIntraBalanceModification7"] = "CashAccountRule, CashAccountOwnerRule",
        ["IIntraBalanceMovements4"] = "CashAccountRule, CashAccountOwnerRule",
        ["IIntraBalancePending5"] = "StatusAndReasonRule",
        ["IMultilateralSettlementRequest2"] = "MovementRecord (2..n)",
        ["IMultilateralSettlementRequestV01"] = "MovementRecord (2..n)",
        ["IOriginalGroupInformation1"] = "StatusReasonInformationRule",
        ["IPEPISATransfer11"] = "InvestorRule, CorporateRule",
        ["IPaymentIdentification13"] = "TransactionIdentificationPresenceRule",
        ["IPaymentIdentification7"] = "TransactionIdentificationPresenceRule",
        ["IPaymentInstruction11"] = "CreditorAgentRule",
        ["IPaymentInstruction17"] = "CreditorAgentRule",
        ["IPaymentInstruction19"] = "CreditorAgentRule",
        ["IPaymentInstruction23"] = "CreditorAgentRule",
        ["IPaymentInstruction31"] = "CreditorAgentRule",
        ["IPaymentInstruction35"] = "CreditorAgentRule",
        ["IPaymentInstruction41"] = "CreditorAgentRule",
        ["IPaymentInstruction42"] = "CreditorAgentRule",
        ["IPaymentInstruction46"] = "CreditorAgentRule",
        ["IPaymentInstruction48"] = "CreditorAgentRule",
        ["IPaymentInstruction5"] = "CreditorAgentRule",
        ["IPaymentInstruction8"] = "CreditorAgentRule",
        ["IPaymentReturnV01"] = "ChargesInformationAndReturnedInstructedAmountRule, InterbankSettlementDateRule",
        ["IPaymentReturnV02"] = "ChargesInformationAndReturnedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IPaymentReturnV03"] = "ChargesInformationAndReturnedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IPaymentReturnV04"] = "ChargesInformationAndReturnedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IPaymentReturnV05"] = "ChargesInformationAndReturnedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IPaymentReturnV06"] = "ChargesInformationAndReturnedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IPaymentReturnV07"] = "ChargesInformationAndReturnedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IPaymentReturnV08"] = "ChargesInformationAndReturnedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IPaymentReturnV09"] = "ChargesInformationAndReturnedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IPaymentReturnV10"] = "ChargesInformationAndReturnedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IPaymentReturnV11"] = "ChargesInformationAndReturnedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IPaymentReturnV12"] = "ChargesInformationAndReturnedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IPaymentReturnV13"] = "ChargesInformationAndReturnedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IPaymentReturnV14"] = "ChargesInformationAndReturnedInstructedAmountRule, TransactionInterbankSettlementDateRule",
        ["IPaymentReturnV15"] = "TransactionInterbankSettlementDateRule",
        ["IPaymentTransaction111"] = "ChargesInformationAndReversedInstructedAmountRule",
        ["IPaymentTransaction112"] = "ChargesInformationAndReturnedInstructedAmountRule",
        ["IPaymentTransaction118"] = "ChargesInformationAndReturnedInstructedAmountRule",
        ["IPaymentTransaction119"] = "ChargesInformationAndReversedInstructedAmountRule",
        ["IPaymentTransaction133"] = "ChargesInformationAndReturnedInstructedAmountRule",
        ["IPaymentTransaction135"] = "ChargesInformationAndReversedInstructedAmountRule",
        ["IPaymentTransaction143"] = "ChargesInformationAndReversedInstructedAmountRule",
        ["IPaymentTransaction146"] = "ChargesInformationAndReturnedInstructedAmountRule",
        ["IPaymentTransaction149"] = "ChargesInformationAndReversedInstructedAmountRule",
        ["IPaymentTransaction159"] = "ChargesInformationAndReturnedInstructedAmountRule",
        ["IPaymentTransaction163"] = "ChargesInformationAndReturnedInstructedAmountRule",
        ["IPaymentTransaction168"] = "ChargesInformationAndReturnedInstructedAmountRule",
        ["IPaymentTransaction182"] = "ChargesInformationAndReversedInstructedAmountRule",
        ["IPaymentTransaction34"] = "ChargesInformationAndReturnedInstructedAmountRule",
        ["IPaymentTransaction36"] = "ChargesInformationAndReversedInstructedAmountRule",
        ["IPaymentTransaction44"] = "ChargesInformationAndReturnedInstructedAmountRule",
        ["IPaymentTransaction45"] = "ChargesInformationAndReversedInstructedAmountRule",
        ["IPaymentTransaction50"] = "ChargesInformationAndReturnedInstructedAmountRule",
        ["IPaymentTransaction51"] = "ChargesInformationAndReversedInstructedAmountRule",
        ["IPaymentTransaction60"] = "ChargesInformationAndReversedInstructedAmountRule",
        ["IPaymentTransaction65"] = "ChargesInformationAndReturnedInstructedAmountRule",
        ["IPaymentTransaction76"] = "ChargesInformationAndReturnedInstructedAmountRule",
        ["IPaymentTransaction81"] = "ChargesInformationAndReversedInstructedAmountRule",
        ["IPaymentTransaction87"] = "ChargesInformationAndReturnedInstructedAmountRule",
        ["IPaymentTransaction88"] = "ChargesInformationAndReversedInstructedAmountRule",
        ["IPaymentTransactionInformation2"] = "ChargesInformationAndReturnedInstructedAmountRule",
        ["IPaymentTransactionInformation27"] = "ChargesInformationAndReturnedInstructedAmountRule",
        ["IPaymentTransactionInformation29"] = "ChargesInformationAndReversedInstructedAmountRule",
        ["IPaymentTransactionInformation5"] = "ChargesInformationAndReversedInstructedAmountRule",
        ["ITaxDetails"] = "CertificateIdentificationAndOrTaxTypeRule",
        ["ITaxInformation2"] = "CertificateIdentificationAndOrTaxTypeRule",
        ["ICorrespondenceNotification1"] = "ExternalCodeRegistryRule",
        ["INotificationOfCorrespondenceV01"] = "ExternalCodeRegistryRule",
        ["INotificationSubType1Choice"] = "ExternalCodeRegistryRule",
        ["INotificationType1Choice"] = "ExternalCodeRegistryRule",
        ["IPartyIdentification266"] = "PartyNameOrLEIRule",
        ["IPartyIdentification59"] = "PartyNameOrLEIRule",
        ["IPaymentIdentification10"] = "TransactionIdentificationPresenceRule",
        ["IPaymentStatusCustomerTrackerReportV03"] = "RejectReturnReasonRule",
        ["IPaymentStatusCustomerTrackerReportV04"] = "RejectReturnReasonRule",
        ["IPaymentStatusTrackerReportV03"] = "RejectReturnReasonRule",
        ["IPaymentStatusTrackerReportV04"] = "RejectReturnReasonRule",
        ["IPaymentStatusTrackerUpdateV04"] = "TrackerInformingPartyRule",
        ["IPaymentStatusTrackerUpdateV05"] = "TrackerInformingPartyRule",
        ["ITrackerStatusAndTransaction18"] = "RejectReturnReasonRule",
        ["ITrackerStatusAndTransaction19"] = "RejectReturnReasonRule",
        ["ITrackerStatusAndTransaction21"] = "RejectReturnReasonRule",
        ["ITrackerStatusAndTransaction22"] = "RejectReturnReasonRule",
        ["pacs.IPaymentStatusReportV02"] = "StatusReasonInformationRule",
        ["pain.IPaymentStatusReportV02"] = "StatusReasonInformationRule",
    };

    private static IEnumerable<(Type Interface, Type Validator)> Validators() =>
        typeof(MultilateralSettlementRequestV02Validator)
            .Assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.IsPublic)
            .SelectMany(t => t.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>))
                .Select(i => (Interface: i.GetGenericArguments()[0], Validator: t)))
            .Where(p => p.Interface.IsInterface && Iso.KindOf(p.Interface) is not null)
            .GroupBy(p => p.Interface)
            .Select(g => g.First())
            .OrderBy(p => p.Interface.Name, StringComparer.Ordinal);

    private static string? Refusal(Type type, Type validatorType)
    {
        object sample;
        try
        {
            sample = IsoSample.Minimal(type);
        }
        catch (InvalidOperationException e)
        {
            return "cannot be made: " + e.Message;
        }
        var validator = Activator.CreateInstance(validatorType)!;
        var result = (FluentValidation.Results.ValidationResult)typeof(IValidator<>)
            .MakeGenericType(type)
            .GetMethod("Validate", [type])!
            .Invoke(validator, [sample])!;
        return result.IsValid ? null : string.Join("; ", result.Errors.Select(e => e.ErrorMessage).Take(2));
    }

    [Fact]
    public void EveryInterfaceWithAValidator_IsValidWithItsMinimalSample_ExceptTheKnownRefusals()
    {
        var all = Validators().ToList();
        // a name that two business areas share (a message of pacs and of pain) is told apart by its area: "pain.IPaymentStatusReportV02"
        var shared = all.GroupBy(p => p.Interface.Name).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet(StringComparer.Ordinal);
        var refused = all
            .Select(p => (Name: shared.Contains(p.Interface.Name) ? p.Interface.Namespace!.Split('.')[^1] + "." + p.Interface.Name : p.Interface.Name,
                Why: Refusal(p.Interface, p.Validator)))
            .Where(r => r.Why is not null)
            .ToDictionary(r => r.Name, r => r.Why!, StringComparer.Ordinal);

        var unexpected = refused.Where(r => !KnownRefusals.ContainsKey(r.Key)).Select(r => $"{r.Key}: {r.Value}").ToList();
        var nowValid = KnownRefusals.Keys.Where(k => !refused.ContainsKey(k)).ToList();

        Assert.True(unexpected.Count == 0, $"{unexpected.Count} refused and not listed:\n" + string.Join("\n", unexpected));
        Assert.True(nowValid.Count == 0, "listed, but valid now (remove them from KnownRefusals): " + string.Join(", ", nowValid));
    }
}
