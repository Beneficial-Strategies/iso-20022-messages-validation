// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation.Components;

public partial class AlternatePartyIdentification2Validator
{
    partial void AddHandWrittenRules()
    {
        // During the coexistence of ISO 15022 and ISO 20022 (when the state says it is in force) the text field is at most 30 characters.
        RuleFor(x => x)
            .Must((_, x, ctx) => ctx.Iso().Coexistence35to30TextFieldRule.Severity == RuleSeverity.None || !ctx.Iso().Coexistence35to30TextFieldRule.Iso15022CoexistenceEnabled || CoexistenceChecks.IsValidTextField(x.AlternateIdentification.Value, 30))
            .WithName("Coexistence35to30TextFieldRule")
            .WithMessage("AlternatePartyIdentification2: During ISO 15022 – 20022 coexistence, AlternateIdentification must be 30 characters or less. The field must not start or end with a slash ‘/’ or contain two consecutive slashes ‘//’. (Coexistence35to30TextFieldRule).");
    }
}
