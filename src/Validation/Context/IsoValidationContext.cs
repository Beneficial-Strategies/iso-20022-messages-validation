// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// The state that the rules of the specification read at run time and that is not in the message itself: whether the period of coexistence
/// with ISO 15022 is in force, and which misplaced values are reported. Every property is a delegate, so a value can be fixed once for a whole validation or
/// computed each time it is read, and a rule asks for the state it needs without knowing which container supplied it.
/// </summary>
/// <remarks>
/// <b>It is not sealed, and must stay that way.</b> The package cannot know every state a rule may need; an application derives from this record for the state that only its own
/// rules read (<c>record CompanyState : IsoValidationContext { ... }</c>), and the conveniences (<see cref="WithCoexistence"/> and the others) keep the derived type through <c>with</c>.
/// A test (<c>IsoValidationContextTests.TheStateStaysExtensible</c>) fails if it is sealed.
/// <para>
/// It is immutable: a container of the message that needs another value makes a copy with <c>with</c> (copying delegates copies references, so it
/// is cheap) and sets it as the scope of its own validation (<see cref="IsoValidationContextExtensions.SetIsoScope"/>). The rules of the
/// children read the nearest scope (<see cref="IsoValidationContextExtensions.Iso"/>). The caller supplies the root state for a call with
/// <see cref="IsoValidationContextExtensions.UseIsoContext{T}"/>; without it, <see cref="Default"/> applies.
/// </para>
/// </remarks>
public record IsoValidationContext
{
    /// <summary>The state when the caller supplies none: the period of coexistence is not in force, and every misplaced value is reported.</summary>
    public static IsoValidationContext Default { get; } = new();

    /// <summary>
    /// Whether the rules that apply only during the coexistence of ISO 15022 and ISO 20022 are checked (the lengths of fields, the characters allowed).
    /// Whether and until when an organization communicates in the two standards is its own decision, so there is no default date: the rules are checked
    /// when this returns <see langword="true"/>.
    /// </summary>
    public Func<bool> Iso15022CoexistenceEnabled { get; init; } = static () => false;

    /// <summary>
    /// Whether a value found in an <c>Additional…</c> free text that looks like a value with a field of its own (a BIC, an IBAN, an LEI, an ISIN) is reported. It is asked once for each
    /// match, with what the match is and where it belongs (<see cref="MisplacedValueCandidate"/>), so a caller can turn off one type of value, one place, or all (the rules say
    /// "unless bilaterally agreed", which only the caller knows). The default reports every match. A match is reported as a warning: the check is a heuristic.
    /// </summary>
    public Func<MisplacedValueCandidate, bool> ReportMisplacedValue { get; init; } = static _ => true;

    /// <summary>A copy in which the coexistence of ISO 15022 and ISO 20022 is (or is not) in force.</summary>
    public IsoValidationContext WithCoexistence(bool enabled) => this with { Iso15022CoexistenceEnabled = () => enabled };

    /// <summary>A copy that reports a misplaced value only where <paramref name="report"/> says so.</summary>
    public IsoValidationContext WithMisplacedValueFilter(Func<MisplacedValueCandidate, bool> report) => this with { ReportMisplacedValue = report };

}

/// <summary>
/// A value in an <c>Additional…</c> free text that looks like a value with a field of its own, as <see cref="IsoValidationContext.ReportMisplacedValue"/> is asked about it.
/// It carries no text of the message. Like the context, it is not sealed.
/// </summary>
/// <param name="SimpleType">The name of the type the value looks like (<c>BICFIIdentifier</c>, <c>IBAN2007Identifier</c>, <c>LEIIdentifier</c>, ...).</param>
/// <param name="AdditionalProperty">The member of the free text that holds it (<c>AdditionalReasonInformation</c>).</param>
/// <param name="TargetProperty">The member next to it where the value belongs (<c>Destination</c>).</param>
public record MisplacedValueCandidate(string SimpleType, string AdditionalProperty, string TargetProperty);
