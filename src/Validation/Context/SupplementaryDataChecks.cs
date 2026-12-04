// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>The checks of the rules that leave the judgement of the supplementary data to the caller (<see cref="ISupplementaryDataChangesRuleBehavior"/>).</summary>
internal static class SupplementaryDataChecks
{
    /// <summary>
    /// The errors that the caller finds in each block of the member <c>SupplementaryData</c> of <paramref name="message"/>, for a rule that says what the supplementary data of the message must not hold.
    /// A finding names the block (<c>SupplementaryData[0]</c>).
    /// </summary>
    internal static IEnumerable<CoexistenceChecks.TextFieldFinding> BlocksAreAccepted(object? message, ISupplementaryDataChangesRuleBehavior settings, string rule)
    {
        if (message is null) yield break;
        var declaring = message.GetType().GetInterfaces().FirstOrDefault(i => i.GetProperty("SupplementaryData") is not null);
        if (declaring?.GetProperty("SupplementaryData")?.GetValue(message) is not IEnumerable<ISupplementaryData1> blocks) yield break;
        var type = declaring.Name.TrimStart('I');  // the interface of the model, not the class of the object
        var index = 0;
        foreach (var block in blocks)
        {
            var property = $"SupplementaryData[{index++}]";
            if (block is null) continue;
            foreach (var error in settings.CheckSupplementaryData(new SupplementaryDataCandidate(rule, type, block)) ?? Enumerable.Empty<string>())
                yield return new CoexistenceChecks.TextFieldFinding(property, error);
        }
    }
}
