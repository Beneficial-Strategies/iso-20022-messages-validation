// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// The state that the rules of the specification read at run time and that is not in the message itself: whether the period of coexistence
/// with ISO 15022 is in force, the date of processing. Every property is a delegate, so a value can be fixed once for a whole validation or
/// computed each time it is read, and a rule asks for the state it needs without knowing which container supplied it.
/// </summary>
/// <remarks>
/// It is immutable: a container of the message that needs another value makes a copy with <c>with</c> (copying delegates copies references, so it
/// is cheap) and sets it as the scope of its own validation (<see cref="IsoValidationContextExtensions.SetIsoScope"/>). The rules of the
/// children read the nearest scope (<see cref="IsoValidationContextExtensions.Iso"/>). The caller supplies the root state for a call with
/// <see cref="IsoValidationContextExtensions.UseIsoContext{T}"/>; without it, <see cref="Default"/> applies.
/// </remarks>
public record IsoValidationContext
{
    /// <summary>The state when the caller supplies none: the period of coexistence is not in force, and the date of processing is today (UTC).</summary>
    public static IsoValidationContext Default { get; } = new();

    /// <summary>
    /// Whether the rules that apply only during the coexistence of ISO 15022 and ISO 20022 are checked (the lengths of fields, the characters allowed).
    /// Whether and until when an organization communicates in the two standards is its own decision, so there is no default date: the rules are checked
    /// when this returns <see langword="true"/>.
    /// </summary>
    public Func<bool> Iso15022CoexistenceEnabled { get; init; } = static () => false;

    /// <summary>The date of processing, as the rules that depend on the current date read it (UTC, without the time of day).</summary>
    public Func<DateTime> CurrentProcessingDate { get; init; } = static () => DateTime.UtcNow.Date;

    /// <summary>A copy in which the coexistence of ISO 15022 and ISO 20022 is (or is not) in force.</summary>
    public IsoValidationContext WithCoexistence(bool enabled) => this with { Iso15022CoexistenceEnabled = () => enabled };

    /// <summary>A copy in which the date of processing is fixed to <paramref name="date"/> (the day of it, without the time).</summary>
    public IsoValidationContext WithProcessingDate(DateTime date) => this with { CurrentProcessingDate = () => date.Date };
}
