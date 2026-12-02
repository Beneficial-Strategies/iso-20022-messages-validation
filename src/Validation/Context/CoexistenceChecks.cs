// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Collections;
using System.Collections.Concurrent;
using System.Reflection;
using System.Text;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>The checks of the rules that apply during the coexistence of ISO 15022 and ISO 20022; they are applied only when <see cref="CoexistenceRuleSettings.Iso15022CoexistenceEnabled"/> of the rule says so.</summary>
internal static class CoexistenceChecks
{
    /// <summary>A text field of ISO 15022: at most <paramref name="maxLength"/> characters, and it does not start or end with a slash or contain two consecutive slashes.</summary>
    internal static bool IsValidTextField(string? value, int maxLength) => TextFieldProblem(value, maxLength) is null;

    /// <summary>What is wrong with a text field of ISO 15022 (see <see cref="IsValidTextField"/>), or <see langword="null"/> when nothing is.</summary>
    internal static string? TextFieldProblem(string? value, int maxLength)
    {
        if (value is null) return null;
        if (CodePointCount(value) > maxLength) return "longer than " + maxLength + " characters";
        if (value.Length > 0 && (value[0] == '/' || value[value.Length - 1] == '/')) return "starts or ends with a slash";
        if (value.IndexOf("//", StringComparison.Ordinal) >= 0) return "contains two consecutive slashes";
        return null;
    }

    /// <summary>
    /// The members of <paramref name="message"/> named in <paramref name="fields"/> (members of the object itself) that are not a text field of ISO 15022 of at most
    /// <paramref name="maxLength"/> characters. A finding names the member and what is wrong with it, not its text.
    /// </summary>
    internal static IEnumerable<TextFieldFinding> TextFieldsAreValid(object? message, int maxLength, params string[] fields)
    {
        if (message is null) yield break;
        foreach (var (member, _) in MembersOf(message.GetType()))
        {
            if (Array.IndexOf(fields, member.Name) < 0) continue;
            var value = member.GetValue(message);
            if (value is null) continue;
            var isList = value is IEnumerable && value is not string && value is not IIsoSimpleType;
            var index = 0;
            foreach (var item in isList ? ((IEnumerable)value).Cast<object?>() : [value])
            {
                var property = isList ? member.Name + "[" + index++ + "]" : member.Name;
                var text = item is string s ? s : (item as IIsoSimpleValue<string>)?.Value;
                var problem = TextFieldProblem(text, maxLength);
                if (problem is not null) yield return new TextFieldFinding(property, problem);
            }
        }
    }

    // The length of a text as XML Schema measures it: a character outside the Basic Multilingual Plane is one character, two UTF-16 units.
    private static int CodePointCount(string value)
    {
        var count = value.Length;
        for (var i = 0; i + 1 < value.Length; i++)
        {
            if (char.IsHighSurrogate(value[i]) && char.IsLowSurrogate(value[i + 1]))
            {
                count--;
                i++;
            }
        }
        return count;
    }

    /// <summary>A text field that a check refuses: where it is (as FluentValidation names a property, <c>IssuerAgent[0].Identification</c>), what is wrong with it, and a property of the same object that the detail refers to (it is made whole with the path of the validator that runs).</summary>
    internal readonly record struct TextFieldFinding(string Property, string Detail, string? Related = null);

    /// <summary>
    /// The text fields of <paramref name="message"/>, at any depth (components, the variant of a choice, each item of a collection), that use a character outside
    /// the ISO 15022 character set X. <paramref name="except"/> names fields that the rule leaves out, as paths of member names from the message
    /// (<c>"CorporateActionDetails/CorporateActionAdditionalInformation/URLAddress"</c>). A finding names the field and the characters that are not allowed, not
    /// the text of the field, which may be private.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>The set is the one the text means, not the one it lists.</b> The text of the rule lists <c>a-z A-Z / - ? : ( ) . , ‘ + { } CR LF</c>: no digits and no
    /// space, which every message has, and the braces that the ISO 15022 (SWIFT) character set X does not have. Taken literally it would refuse nearly every
    /// text field, so we apply the ISO 15022 character set X as it is defined (letters, digits, space, <c>/ - ? : ( ) . , ' +</c>, CR and LF), with the ASCII
    /// apostrophe, on the ruling of the maintainer (issue 94). It is what we THINK they MEANT, not what they SAID; when the standard corrects the text, this is
    /// the place to change.
    /// </para>
    /// <para>
    /// A text field is a member whose ISO simple type is of the kind Text (<c>Max35Text</c>, <c>Max140Text</c>, <c>RestrictedFINXMax350Text</c>…): the
    /// interface says so with <c>[IsoSimpleType]</c>, also where the value is a plain <c>string</c> (the large texts). A rule that says "all fields" is checked the
    /// same way: a code, an identifier, a number or a date has only characters of the set already.
    /// </para>
    /// </remarks>
    internal static IEnumerable<TextFieldFinding> AllTextFieldsInCharacterSetX(object? message, params string[] except)
    {
        if (message is null) yield break;
        foreach (var (property, text, _, _) in TextFields(message, string.Empty, string.Empty, except, depth: 0))
        {
            var outside = text.Where(c => !InCharacterSetX(c)).Distinct().Select(Describe).ToList();
            if (outside.Count > 0) yield return new TextFieldFinding(property, "characters not allowed in ISO 15022 character set X: " + string.Join(", ", outside));
        }
    }

    private static bool InCharacterSetX(char c) =>
        (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || " /-?:().,'+\r\n".IndexOf(c) >= 0;

    private static string Describe(char c) => c > ' ' && c < '\u007f' ? "'" + c + "'" : "U+" + ((int)c).ToString("X4", System.Globalization.CultureInfo.InvariantCulture);

    // The members of the model interfaces that an object implements, and whether each is a text field: one lookup for each runtime type.
    private static readonly ConcurrentDictionary<Type, (PropertyInfo Property, bool IsText)[]> Members = new();

    internal static (PropertyInfo Property, bool IsText)[] MembersOf(Type type) =>
        Members.GetOrAdd(type, t => t.GetInterfaces()
            .Where(i => i.Namespace is not null && i.Namespace.StartsWith("BeneficialStrategies.Iso20022", StringComparison.Ordinal) && !i.IsGenericType)
            .SelectMany(i => i.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            .Where(p => p.GetIndexParameters().Length == 0)
            .GroupBy(p => p.Name)
            .Select(g => g.First())
            .Select(p => (p, p.GetCustomAttribute<IsoSimpleTypeAttribute>() is { } a && a.SimpleType.ToString().EndsWith("Text", StringComparison.Ordinal)))
            .ToArray());

    // Every text value below an object with the name of its property, <c>IssuerAgent[0].Identification</c>; "path" is the same without the indexes, with slashes,
    // as the exceptions of a rule write it.
    internal static IEnumerable<(string Property, string Text, string Declaring, string Member)> TextFields(object value, string path, string property, string[] except, int depth)
    {
        if (depth > 64) yield break; // a message is a tree; this stops a cycle in an object of the caller's own
        foreach (var (member, isText) in MembersOf(value.GetType()))
        {
            var memberPath = path.Length == 0 ? member.Name : path + "/" + member.Name;
            if (Array.IndexOf(except, memberPath) >= 0) continue;
            var memberValue = member.GetValue(value);
            if (memberValue is null) continue;
            var memberProperty = property.Length == 0 ? member.Name : property + "." + member.Name;
            var isList = memberValue is IEnumerable && memberValue is not string && memberValue is not IIsoSimpleType;
            var index = 0;
            foreach (var item in isList ? ((IEnumerable)memberValue).Cast<object?>() : [memberValue])
            {
                var itemProperty = isList ? memberProperty + "[" + index++ + "]" : memberProperty;
                if (item is null) continue;
                if (isText)
                {
                    var text = item is string s ? s : (item as IIsoSimpleValue<string>)?.Value;
                    if (text is not null) yield return (itemProperty, text, member.DeclaringType?.Name ?? string.Empty, member.Name);
                }
                else if (item is not IIsoSimpleType && MembersOf(item.GetType()).Length > 0) // a component, or the variant of a choice
                {
                    foreach (var found in TextFields(item, memberPath, itemProperty, except, depth + 1)) yield return found;
                }
            }
        }
    }

    /// <summary>
    /// The amounts of <paramref name="message"/>, at any depth, whose text is longer than <paramref name="maxLength"/> characters, the decimal point and a sign included
    /// (the amount of ISO 15022 is at most 15). An amount is a value of an amount type (<c>ActiveCurrencyAndAmount</c> and its kind); its text is its number written as the
    /// serializer writes it in XML (<c>Iso20022XmlSerializer.SerializeAmount</c>): the invariant culture, the digits as they were given (a trailing zero counts), a minus sign when there is one. A finding names the
    /// amount and says how long it is; it does not echo the number.
    /// </summary>
    internal static IEnumerable<TextFieldFinding> AmountsAreShort(object? message, int maxLength)
    {
        if (message is null) yield break;
        foreach (var (property, text, isAmount, _) in NumberLeaves(message, string.Empty, underQuantity: false, depth: 0))
        {
            if (isAmount && text.Length > maxLength) yield return new TextFieldFinding(property, "longer than " + maxLength + " characters (" + text.Length + ")");
        }
    }

    /// <summary>
    /// The quantities of <paramref name="message"/>, at any depth, whose text is longer than <paramref name="maxLength"/> characters, the decimal point and a sign
    /// included. A quantity is every number held by any variant of a quantity choice (<c>FinancialInstrumentQuantity1Choice</c>: the units, the face amount, the amortised
    /// value; <c>Quantity6Choice</c> and the others), written as in <see cref="AmountsAreShort"/>. The ruling of the maintainer (issue 103): all variants.
    /// </summary>
    internal static IEnumerable<TextFieldFinding> QuantitiesAreShort(object? message, int maxLength)
    {
        if (message is null) yield break;
        foreach (var (property, text, _, underQuantity) in NumberLeaves(message, string.Empty, underQuantity: false, depth: 0))
        {
            if (underQuantity && text.Length > maxLength) yield return new TextFieldFinding(property, "longer than " + maxLength + " characters (" + text.Length + ")");
        }
    }

    // Every number below an object, with the name of its property: an amount (a value of an amount type), or a decimal simple type (the units of a quantity). "underQuantity"
    // says that a quantity choice is on the way to it. The text is the number as the type writes it; where the type is a record of an amount and a currency, it is the amount alone.
    private static IEnumerable<(string Property, string Text, bool IsAmount, bool UnderQuantity)> NumberLeaves(object value, string property, bool underQuantity, int depth)
    {
        if (depth > 64) yield break; // a message is a tree; this stops a cycle in an object of the caller's own
        foreach (var (member, _) in MembersOf(value.GetType()))
        {
            var memberValue = member.GetValue(value);
            if (memberValue is null) continue;
            var memberProperty = property.Length == 0 ? member.Name : property + "." + member.Name;
            var memberType = member.PropertyType.IsGenericType ? member.PropertyType.GetGenericArguments()[0] : member.PropertyType;
            var here = underQuantity || (memberType.IsInterface && memberType.Name.Contains("Quantity") && memberType.Name.EndsWith("Choice", StringComparison.Ordinal));
            var isList = memberValue is IEnumerable && memberValue is not string && memberValue is not IIsoSimpleType && memberValue is not IIsoAmount;
            var index = 0;
            foreach (var item in isList ? ((IEnumerable)memberValue).Cast<object?>() : [memberValue])
            {
                var itemProperty = isList ? memberProperty + "[" + index++ + "]" : memberProperty;
                if (item is null) continue;
                if (item is IIsoAmount)
                {
                    yield return (itemProperty, AmountText(item), true, here);
                }
                else if (item is IIsoSimpleValue<decimal> number)
                {
                    yield return (itemProperty, number.ToString() ?? string.Empty, false, here);
                }
                else if (item is not IIsoSimpleType && MembersOf(item.GetType()).Length > 0) // a component, or the variant of a choice
                {
                    foreach (var found in NumberLeaves(item, itemProperty, here, depth + 1)) yield return found;
                }
            }
        }
    }

    // The number of an amount as the serializer writes it: Iso20022XmlSerializer.SerializeAmount puts the currency in the Ccy attribute and the number as
    // amount.ToString(CultureInfo.InvariantCulture) (the JSON converter of a decimal does the same), so the sign and the digits as given, a trailing zero included, are the text, and the
    // currency is not. A simple type writes itself in the same way (its ToString is that text); a record of a currency and an amount does not, so its Amount is written.
    private static string AmountText(object amount) =>
        amount.GetType().GetProperty("Amount")?.GetValue(amount) is decimal d ? d.ToString(System.Globalization.CultureInfo.InvariantCulture) : amount.ToString() ?? string.Empty;

    /// <summary>
    /// The references of ISO 15022 (transaction and document identifications): at most <paramref name="maxLength"/> characters, no slash at the start or the end,
    /// no two slashes in a row. <paramref name="fields"/> names them in two forms. A plain name (<c>"PoolIdentification"</c>) is a member of the object itself.
    /// A <c>Type.Member</c> name (<c>"DocumentIdentification11.Identification"</c>) is a member of a component below a <b>message</b>, found wherever the message holds that
    /// component; it is for the references in components that do not carry the rule themselves, whose bare <c>Identification</c> must not be taken by name alone (in other
    /// components it is an account, a security or a party). A finding names the property and what is wrong with it, not the text.
    /// </summary>
    internal static IEnumerable<TextFieldFinding> ReferenceFieldsAreValid(object? message, int maxLength, params string[] fields)
    {
        if (message is null) yield break;
        foreach (var finding in TextFieldsAreValid(message, maxLength, fields.Where(f => f.IndexOf('.') < 0).ToArray())) yield return finding;
        if (message is not IOuterRecord) yield break;
        var nested = new HashSet<string>(fields.Where(f => f.IndexOf('.') >= 0), StringComparer.Ordinal);
        if (nested.Count == 0) yield break;
        foreach (var (property, text, declaring, member) in TextFields(message, string.Empty, string.Empty, Array.Empty<string>(), depth: 0))
        {
            if (!nested.Contains((declaring.StartsWith("I", StringComparison.Ordinal) ? declaring.Substring(1) : declaring) + "." + member)) continue;
            var problem = TextFieldProblem(text, maxLength);
            if (problem is not null) yield return new TextFieldFinding(property, problem);
        }
    }
}
