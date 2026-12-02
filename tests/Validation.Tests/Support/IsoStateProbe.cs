// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// A validator that records the state it was given, to test what a container passes down: put it where the child validator would be, validate the
/// container, and look at <see cref="Seen"/> (one entry for each object it validated, in order).
/// </summary>
public sealed class IsoStateProbe<T> : AbstractValidator<T>
{
    private readonly List<IsoValidationContext> _seen = [];

    /// <summary>The state in force at each object the probe validated.</summary>
    public IReadOnlyList<IsoValidationContext> Seen => _seen;

    /// <summary>Whether the coexistence was in force at each object, in the order they were validated.</summary>
    public IEnumerable<bool> Coexistence => _seen.Select(iso => iso.CoexistenceCharacterSetXRule.Iso15022CoexistenceEnabled);

    /// <summary>Makes the probe.</summary>
    public IsoStateProbe() => RuleFor(x => x).Custom((_, ctx) => _seen.Add(((IValidationContext)ctx).Iso()));
}
