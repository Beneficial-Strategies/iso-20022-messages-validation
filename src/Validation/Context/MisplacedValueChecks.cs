// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Collections;
using System.Collections.Concurrent;
using System.Reflection;
using System.Text.RegularExpressions;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// The check of the rules that say an <c>Additional…</c> free text "must not contain information that can be provided in a structured field": a value that has a field of its own
/// next to the free text is found in the text. It is a heuristic, so each match is reported as a warning, with where it is and where it belongs, and never with the value (which may
/// be private).
/// </summary>
internal static class MisplacedValueChecks
{
    // The simple types whose values are distinctive enough to be taken for what they are in a free text: a BIC, an IBAN, an LEI, an ISIN, a UUID. Other types (a date, a currency, a
    // country, a short code) match ordinary words and numbers; they are added only when measured.
    private static readonly Regex Eligible = new(
        @"^(?:AnyBIC|BICFI|BICNonFI|BIC)(?:Dec2014)?Identifier$|^IBAN(?:2007)?Identifier$|^LEIIdentifier$|^ISIN(?:Oct2015|2021)?Identifier$|^UUIDv4Identifier$",
        RegexOptions.CultureInvariant);

    // A type with the pattern of its values and the way to confirm a match: its own constructor, which also checks the check digits (an IBAN, an LEI, an ISIN).
    private static readonly ConcurrentDictionary<Type, (Regex? Pattern, ConstructorInfo? Constructor)> Types = new();

    private static (Regex? Pattern, ConstructorInfo? Constructor) Describe(Type type) =>
        Types.GetOrAdd(type, t =>
        {
            var pattern = t.GetField("Pattern", BindingFlags.Public | BindingFlags.Static)?.GetRawConstantValue() as string;
            return (pattern is null ? null : new Regex(pattern, RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100)), t.GetConstructor(new[] { typeof(string) }));
        });

    /// <summary>
    /// The values found in the free texts of <paramref name="container"/> named in <paramref name="additionalMembers"/> (a text, a list of texts, or a component that holds texts)
    /// that look like the value of a sibling: a member of the same object whose type is one of the distinctive identifiers, a member of a sibling component, or the value of a variant of a sibling choice. A value is a token of the text (the text is split at
    /// spaces and punctuation) that the pattern of the sibling's type matches whole, and, where the type checks its check digits, that its constructor accepts. A finding says where
    /// in the text the value is (the characters), what it looks like and which sibling it belongs in; the <paramref name="settings"/> of the rule decide whether it is reported.
    /// </summary>
    internal static IEnumerable<CoexistenceChecks.TextFieldFinding> AdditionalTextsHoldAStructuredValue(object? container, IMisplacedValueReportingChangesRuleBehavior settings, params string[] additionalMembers)
    {
        if (container is null) yield break;
        var members = CoexistenceChecks.MembersOf(container.GetType());
        var candidates = new List<(Type Type, string Member)>();
        foreach (var (member, _) in members)
        {
            if (Array.IndexOf(additionalMembers, member.Name) >= 0) continue;
            candidates.AddRange(CandidatesOf(member));
        }
        if (candidates.Count == 0) yield break;
        foreach (var (member, _) in members)
        {
            if (Array.IndexOf(additionalMembers, member.Name) < 0) continue;
            var value = member.GetValue(container);
            if (value is null) continue;
            foreach (var (property, text) in Texts(value, member.Name))
            {
                var tokens = Tokens(text).ToList();
                foreach (var (start, length) in tokens)
                {
                    var token = text.Substring(start, length);
                    var reported = new HashSet<string>(StringComparer.Ordinal);
                    foreach (var (type, target) in candidates)
                    {
                        // A BIC has no check digit, and any uppercase word of 8 or 11 letters has its shape (every one of them in a dictionary does), so in a text of words a BIC is
                        // taken only where it is the whole text. The identifiers with a check digit (IBAN, LEI, ISIN) and the UUID are found among words.
                        if (IsBic(type) && tokens.Count != 1) continue;
                        if (reported.Contains(target) || !LooksLike(type, token)) continue;
                        if (!settings.ReportMisplacedValue(new MisplacedValueCandidate(type.Name, member.Name, target))) continue;
                        reported.Add(target);
                        yield return new CoexistenceChecks.TextFieldFinding(
                            property, "characters " + (start + 1) + "-" + (start + length) + " seem to be a " + type.Name + "; the value belongs in ", target);
                    }
                }
            }
        }
    }

    private static bool IsBic(Type type) => type.Name.Contains("BIC");

    private static bool IsEligible(Type type) => Eligible.IsMatch(type.Name) && Describe(type).Pattern is not null;

    // The places next to a free text where one of the distinctive values belongs: a sibling of such a type (Identifier), a member of a sibling component (Destination.Identifier), or the
    // value of a variant of a sibling choice (Destination.BICFI). The reach is the siblings and one level below them, not the ancestors.
    private static IEnumerable<(Type Type, string Member)> CandidatesOf(PropertyInfo member)
    {
        var type = ElementType(member.PropertyType);
        if (IsEligible(type))
        {
            yield return (type, member.Name);
        }
        else if (type.IsInterface && typeof(IIsoChoice).IsAssignableFrom(type))
        {
            foreach (var variant in VariantsOf(type))
            {
                if (variant.GetProperty("Value") is { } value && IsEligible(ElementType(value.PropertyType)))
                    yield return (ElementType(value.PropertyType), member.Name + "." + variant.Name.Substring(1));
            }
        }
        else if (type.IsInterface && typeof(IIsoComponent).IsAssignableFrom(type))
        {
            foreach (var inner in type.GetProperties())
            {
                if (IsEligible(ElementType(inner.PropertyType))) yield return (ElementType(inner.PropertyType), member.Name + "." + inner.Name);
            }
        }
    }

    // The variants of a choice: the interfaces of the namespace named for it (Choices.RateType11Choice for IRateType11Choice) that extend it. One scan of the assembly, kept.
    private static readonly ConcurrentDictionary<Assembly, ILookup<string, Type>> InterfacesByNamespace = new();

    private static IEnumerable<Type> VariantsOf(Type choice) =>
        InterfacesByNamespace
            .GetOrAdd(choice.Assembly, a => a.GetTypes().Where(t => t.IsInterface && t.Namespace is not null).ToLookup(t => t.Namespace!, StringComparer.Ordinal))[choice.Namespace + "." + choice.Name.Substring(1)]
            .Where(t => choice.IsAssignableFrom(t) && t != choice);

    private static Type ElementType(Type type)
    {
        if (type.IsGenericType)
        {
            var definition = type.GetGenericTypeDefinition();
            if (definition == typeof(Nullable<>) || typeof(IEnumerable).IsAssignableFrom(type)) return ElementType(type.GetGenericArguments()[0]);
        }
        return type;
    }

    private static bool LooksLike(Type type, string token)
    {
        var (pattern, constructor) = Describe(type);
        if (pattern is null) return false;
        try
        {
            if (!pattern.IsMatch(token)) return false;
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
        if (constructor is null) return true;
        try
        {
            constructor.Invoke(new object[] { token });
            return true;
        }
        catch (TargetInvocationException)
        {
            return false; // the pattern matches, the type does not accept it (a check digit that does not hold)
        }
    }

    // The texts below a value, with the name of each (AdditionalInformation[0].Narrative).
    private static IEnumerable<(string Property, string Text)> Texts(object value, string property)
    {
        if (value is string s)
        {
            yield return (property, s);
        }
        else if (value is IIsoSimpleValue<string> simple)
        {
            if (simple.Value is { } text) yield return (property, text);
        }
        else if (value is IEnumerable list && value is not IIsoSimpleType)
        {
            var index = 0;
            foreach (var item in list)
            {
                if (item is null) { index++; continue; }
                foreach (var found in Texts(item, property + "[" + index + "]")) yield return found;
                index++;
            }
        }
        else if (value is not IIsoSimpleType)
        {
            foreach (var (path, text, _, _) in CoexistenceChecks.TextFields(value, string.Empty, property, Array.Empty<string>(), depth: 0)) yield return (path, text);
        }
    }

    // The tokens of a text: what lies between spaces and punctuation. A hyphen and a slash stay inside a token (a UUID has hyphens).
    private static IEnumerable<(int Start, int Length)> Tokens(string text)
    {
        var start = -1;
        for (var i = 0; i <= text.Length; i++)
        {
            var delimiter = i == text.Length || char.IsWhiteSpace(text[i]) || ",;:.()[]{}<>\"'=|!?".IndexOf(text[i]) >= 0;
            if (delimiter)
            {
                if (start >= 0) yield return (start, i - start);
                start = -1;
            }
            else if (start < 0)
            {
                start = i;
            }
        }
    }
}
