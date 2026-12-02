// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// The state that the rules of the specification read at run time and that is not in the message itself: whether the period of coexistence
/// with ISO 15022 is in force, which misplaced values are reported, and whatever the application wants to derive from the message (<see cref="UpdateContextForMessage"/>). Every property is a delegate, so a value can be fixed once for a whole validation or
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

    /// <summary>
    /// Called once at the start of the validation of each message, before any rule, with the state as it stands (the caller's, the one registered, or <see cref="Default"/>) and the
    /// message; it returns the state that the validation of <b>this message</b> uses. It is the place for what depends on the message: the agreements between its sender and receiver,
    /// a window of settlement, the code values agreed, the functions that look up something. It may change anything; the state it returns is the only one the rules see, and a
    /// <see langword="null"/> result keeps the state it was given. The message is an <see cref="IOuterRecord"/>: an updater that wants a message type, or what the caller put in a derived
    /// state (the sender and receiver that the transport knows), casts. The default returns the state unchanged.
    /// </summary>
    /// <remarks>
    /// It is called by every validator of a message (a validator of a component or a choice does not call it), from <c>PreValidate</c>, so it is synchronous: a lookup that waits (a database)
    /// holds the thread, even in <c>ValidateAsync</c>; keep what it reads cached, or resolve it before the call and hand it over as the state of the call. It may be called by
    /// several validations at the same time and must be safe for that. An exception it throws ends the validation. Set it with <see cref="WithMessageUpdater"/>, which adds to the
    /// ones set before instead of replacing them.
    /// </remarks>
    public Func<IsoValidationContext, IOuterRecord, IsoValidationContext> UpdateContextForMessage { get; init; } = static (iso, _) => iso;

    /// <summary>
    /// A copy that also runs <paramref name="update"/> when a message is validated, <b>after</b> the updaters that were set before it: each gets the state that the one before it
    /// returned (a <see langword="null"/> result is taken as "no change"), so independent parts of an application can each add theirs, in the order they were added.
    /// </summary>
    public IsoValidationContext WithMessageUpdater(Func<IsoValidationContext, IOuterRecord, IsoValidationContext?> update)
    {
        if (update is null) throw new ArgumentNullException(nameof(update));
        var earlier = UpdateContextForMessage;
        return this with
        {
            UpdateContextForMessage = (iso, message) =>
            {
                var first = earlier(iso, message) ?? iso;
                return update(first, message) ?? first;
            },
        };
    }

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
