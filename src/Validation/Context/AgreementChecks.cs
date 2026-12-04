// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Collections;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>The checks of the rules that say the use of an element must be agreed between the parties; whether it was agreed is the caller's to say (<see cref="IAgreementChangesRuleBehavior"/>).</summary>
internal static class AgreementChecks
{
    /// <summary>
    /// The elements named in <paramref name="elements"/> that are in use in <paramref name="message"/> (a single value is set, a collection has an item) and that
    /// <paramref name="settings"/> says were not agreed. With no element named, every element of the message that is in use is asked about, for a rule that is about the use of the
    /// elements of the type as a whole.
    /// </summary>
    internal static IEnumerable<CoexistenceChecks.TextFieldFinding> UsedElementsAreAgreed(object? message, IAgreementChangesRuleBehavior settings, string rule, params string[] elements)
    {
        if (message is null) yield break;
        var type = message.GetType();
        foreach (var (member, _) in CoexistenceChecks.MembersOf(type))
        {
            if (elements.Length > 0 && Array.IndexOf(elements, member.Name) < 0) continue;
            var value = member.GetValue(message);
            if (!IsUsed(value)) continue;
            if (!settings.BilateralAgreementsEnabled)
            {
                yield return new CoexistenceChecks.TextFieldFinding(member.Name, "Data not allowed when bilateral agreements not enabled");
                continue;
            }
            var typeName = member.DeclaringType is { } declaring ? declaring.Name.TrimStart('I') : type.Name;  // the interface of the model that declares the element, not the class of the object
            foreach (var error in settings.CheckAgreement(new AgreementCandidate(rule, typeName, member.Name, value)) ?? Array.Empty<string>())
                yield return new CoexistenceChecks.TextFieldFinding(member.Name, error);
        }
    }

    /// <summary>
    /// For a rule that says the use of the component itself must be agreed (the component is the element): where bilateral agreements are not enabled, its use is a failure; where they are, the caller is
    /// given the component (<see cref="AgreementCandidate.Element"/> is the name of its type) and returns what is wrong with it.
    /// </summary>
    internal static IEnumerable<CoexistenceChecks.TextFieldFinding> ComponentIsAgreed(object? component, IAgreementChangesRuleBehavior settings, string rule)
    {
        if (component is null) yield break;
        var typeName = component.GetType().GetInterfaces().FirstOrDefault(i => i.Name.StartsWith("I", StringComparison.Ordinal) && i.Namespace?.StartsWith("BeneficialStrategies.Iso20022", StringComparison.Ordinal) == true)?.Name.Substring(1) ?? component.GetType().Name;
        if (!settings.BilateralAgreementsEnabled)
        {
            yield return new CoexistenceChecks.TextFieldFinding(string.Empty, "Data not allowed when bilateral agreements not enabled");
            yield break;
        }
        foreach (var error in settings.CheckAgreement(new AgreementCandidate(rule, typeName, typeName, component)) ?? Array.Empty<string>())
            yield return new CoexistenceChecks.TextFieldFinding(string.Empty, error);
    }

    private static bool IsUsed(object? value) =>
        value is not null && (value is string or IIsoSimpleType || value is not IEnumerable items || items.Cast<object?>().Any());
}
