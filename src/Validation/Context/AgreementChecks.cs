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
            if (!settings.IsAgreed(new AgreementCandidate(rule, typeName, member.Name, value)))
                yield return new CoexistenceChecks.TextFieldFinding(member.Name, "is used and no agreement for its use is known");
        }
    }

    private static bool IsUsed(object? value) =>
        value is not null && (value is string or IIsoSimpleType || value is not IEnumerable items || items.Cast<object?>().Any());
}
