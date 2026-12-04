// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>The rules that the message cannot decide, and the guidelines: the object is given to the caller (<see cref="IDelegatedRuleChangesRuleBehavior"/>, <see cref="IGuidelineChangesRuleBehavior"/>).</summary>
internal static class DelegatedChecks
{
    /// <summary>Gives <paramref name="data"/> to the judgement of the caller for <paramref name="rule"/>; each text it returns is a failure of the rule.</summary>
    internal static void Judge<T>(this ValidationContext<T> ctx, T data, string rule, string type, string text)
    {
        if (data is null || ctx.Iso().SettingsOf(rule) is not { } settings || settings.Severity == RuleSeverity.None || settings is not IDelegatedRuleChangesRuleBehavior judge) return;
        foreach (var violation in judge.JudgeRule(new DelegatedRuleCandidate(rule, text, type, data, ((IValidationContext)ctx).ParentContext?.InstanceToValidate)) ?? Array.Empty<string>())
            ctx.Report(rule, type + ": " + text + " (" + rule + ").", string.Empty, violation);
    }

    /// <summary>Gives <paramref name="data"/> to the caller for the guideline <paramref name="rule"/>; each departure it returns is a failure of the rule, a warning unless the caller says otherwise.</summary>
    internal static void Guide<T>(this ValidationContext<T> ctx, T data, string rule, string type, string text)
    {
        if (data is null || ctx.Iso().SettingsOf(rule) is not { } settings || settings.Severity == RuleSeverity.None || settings is not IGuidelineChangesRuleBehavior guide) return;
        foreach (var violation in guide.CheckGuideline(new GuidelineCandidate(rule, text, type, data, ((IValidationContext)ctx).ParentContext?.InstanceToValidate)) ?? Array.Empty<GuidelineViolation>())
            ctx.Report(rule, type + ": " + text + " (" + rule + ").", violation.Property ?? string.Empty, violation.Message);
    }
}
