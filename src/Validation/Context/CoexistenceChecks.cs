// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>The checks of the rules that apply during the coexistence of ISO 15022 and ISO 20022; they are applied only when <see cref="IsoValidationContext.Iso15022CoexistenceEnabled"/> says so.</summary>
internal static class CoexistenceChecks
{
    /// <summary>A text field of ISO 15022: at most <paramref name="maxLength"/> characters, and it does not start or end with a slash or contain two consecutive slashes.</summary>
    internal static bool IsValidTextField(string? value, int maxLength)
    {
        if (value is null) return true;
        return CodePointCount(value) <= maxLength
            && !(value.Length > 0 && (value[0] == '/' || value[value.Length - 1] == '/'))
            && value.IndexOf("//", StringComparison.Ordinal) < 0;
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
}
