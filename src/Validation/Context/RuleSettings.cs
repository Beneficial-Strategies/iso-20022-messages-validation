// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>What a rule does when its condition is not met, set for one rule by its name (<see cref="RuleSettings.Severity"/>).</summary>
public enum RuleSeverity
{
    /// <summary>The failure is an error: the validation is not valid.</summary>
    Error = 0,

    /// <summary>The failure is a warning (<c>ValidationFailure.Severity</c> is <c>Warning</c>); FluentValidation still lists it among the failures.</summary>
    Warning = 1,

    /// <summary>The rule is not checked: it is turned off.</summary>
    None = 2,
}

/// <summary>
/// Implemented by every rule that has settings: whether a failure of the rule is an error or a warning, or the rule is not checked at all. The common base <see cref="RuleSettings"/>
/// implements it, so far; a rule that needs another implementation is free to have it.
/// </summary>
public interface ISeverityChangesRuleBehavior
{
    /// <summary>Whether a failure of the rule is an error or a warning, or the rule is not checked at all (<see cref="RuleSeverity.None"/>).</summary>
    RuleSeverity Severity { get; init; }
}

/// <summary>
/// What the caller controls of a rule of the specification that has something to control. <see cref="IsoValidationContext"/> has a member for each such rule, named as the rule is in the
/// specification (<c>iso.CoexistenceCharacterSetXRule</c>), and the rule reads all of its state from that member and from nothing else; the name is the <c>ErrorCode</c> of its failures. What
/// a rule reads is told by the interfaces its settings implement (<see cref="ISeverityChangesRuleBehavior"/> and the others below), not by the class: rules may share a record today and have
/// records of their own tomorrow. A rule with nothing to control has no member.
/// </summary>
public record RuleSettings : ISeverityChangesRuleBehavior, IDelegatedRuleChangesRuleBehavior, IGuidelineChangesRuleBehavior
{
    /// <inheritdoc/>
    public RuleSeverity Severity { get; init; } = RuleSeverity.Error;

    /// <inheritdoc/>
    public Func<DelegatedRuleCandidate, IEnumerable<string>> JudgeRule { get; init; } = static _ => Array.Empty<string>();

    /// <inheritdoc/>
    public Func<GuidelineCandidate, IEnumerable<GuidelineViolation>> CheckGuideline { get; init; } = static _ => Array.Empty<GuidelineViolation>();
}

/// <summary>
/// Implemented by any rule that can behave differently when coexistence with ISO 15022 is required.
/// </summary>
public interface ICoexistenceWith15022ChangesRuleBehavior
{
    /// <summary>
    /// Whether the rule is checked: whether the period of coexistence is in force. Whether and until when an organization communicates in the two standards is its own decision, so there is no
    /// default date, and the rule is not checked unless this is <see langword="true"/>. It differs from one counterparty to another (a partner with an older system), so the updater of each
    /// message (<see cref="IsoValidationContext.UpdateContextForMessage"/>) is where to set it for the senders that need it.
    /// </summary>
    bool Iso15022CoexistenceEnabled { get; init; }
}


/// <summary>The settings of a rule that applies only during the coexistence of ISO 15022 and ISO 20022 (the lengths of fields, the characters allowed).</summary>
public record CoexistenceRuleSettings : RuleSettings, ICoexistenceWith15022ChangesRuleBehavior
{
    /// <inheritdoc/>
    public bool Iso15022CoexistenceEnabled { get; init; }
}

/// <summary>Implemented by any rule that counts or compares the items of a collection ("only a single occurrence of A or B", "the values must all be different").</summary>
public interface IOccurrenceKeyChangesRuleBehavior
{
    /// <summary>
    /// Says when two items of the collection are <b>the same</b>. It is asked for each item the rule looks at, with the rule, the collection and the item
    /// (<see cref="OccurrenceCandidate"/>), and returns a key: two items with equal keys (the key's own <see cref="object.Equals(object?)"/>, which a record or a tuple gives by
    /// value) are one occurrence. The text of the specification does not say what makes an occurrence the same as another, so the caller may. The default reads it as plainly
    /// as it is said: for a rule of a single occurrence (<see cref="OccurrenceKind.Occurrence"/>) every item is an occurrence of its own, so at most one item may be of the named
    /// alternatives; for a rule of different values (<see cref="OccurrenceKind.Value"/>) the key is the text of the value.
    /// </summary>
    Func<OccurrenceCandidate, object?> OccurrenceKey { get; init; }
}

/// <summary>The settings of a rule that counts or compares the items of a collection.</summary>
public record OccurrenceRuleSettings : RuleSettings, IOccurrenceKeyChangesRuleBehavior
{
    /// <inheritdoc/>
    public Func<OccurrenceCandidate, object?> OccurrenceKey { get; init; } = static candidate => candidate.Kind == OccurrenceKind.Value ? RuleOps.Key(candidate.Item) : new object();
}

/// <summary>
/// Implemented by any rule that says an <c>Additional…</c> free text must not hold information that has a field of its own. The check is a heuristic, so a rule of this kind is a warning
/// by default (the settings that implement it set <see cref="ISeverityChangesRuleBehavior.Severity"/> so).
/// </summary>
public interface IMisplacedValueReportingChangesRuleBehavior
{
    /// <summary>
    /// Whether a value found in the free text that looks like a value with a field of its own (a BIC, an IBAN, an LEI, an ISIN) is reported. It is asked once for each match, with what
    /// the match is and where it belongs (<see cref="MisplacedValueCandidate"/>), so a caller can turn off one type of value or one place (the rules say "unless bilaterally agreed",
    /// which only the caller knows). The default reports every match.
    /// </summary>
    Func<MisplacedValueCandidate, bool> ReportMisplacedValue { get; init; }
}

/// <summary>The settings of a rule that says an <c>Additional…</c> free text must not hold information that has a field of its own: a warning by default.</summary>
public record MisplacedValueRuleSettings : RuleSettings, IMisplacedValueReportingChangesRuleBehavior
{
    /// <summary>The default severity of a match is <see cref="RuleSeverity.Warning"/>.</summary>
    public MisplacedValueRuleSettings() => Severity = RuleSeverity.Warning;

    /// <inheritdoc/>
    public Func<MisplacedValueCandidate, bool> ReportMisplacedValue { get; init; } = static _ => true;
}

/// <summary>
/// Implemented by any rule that says the use of an element "must be agreed" between the parties ("if InvestorCapacity is used, then the use of the codes needs to be bilaterally agreed").
/// Whether anything was agreed is not in the message, so it is the caller who tells.
/// </summary>
public interface IAgreementChangesRuleBehavior
{
    /// <summary>
    /// Checks the use of an element against the agreement, once for each element of the message that the rule finds in use (<see cref="AgreementCandidate"/>: the rule, the type that holds the element, the
    /// element and what the message provides there), and returns what is wrong with it, as the text of each; each text is a failure that names the element, and an empty result means the use was agreed.
    /// The default returns an empty array, so that a rule of this kind fails only where the caller says an agreement does not exist (a counterparty without one: set it in the updater of the message,
    /// <see cref="IsoValidationContext.UpdateContextForMessage"/>).
    /// </summary>
    Func<AgreementCandidate, IEnumerable<string>> CheckAgreement { get; init; }

    /// <summary>
    /// Whether bilateral agreements are in force between the parties of the message (the first of two steps). When they are not, data that the specification allows only by agreement is not allowed:
    /// each element in use is a failure, "Data not allowed when bilateral agreements not enabled", and <see cref="CheckAgreement"/> is not asked. When they are, <see cref="CheckAgreement"/> is given what the message provides.
    /// The default is <see langword="true"/>, so that a caller who says nothing is not refused for data that an agreement may well allow.
    /// </summary>
    bool BilateralAgreementsEnabled { get; init; }
}

/// <summary>The settings of a rule that says the use of an element must be agreed between the parties.</summary>
public record AgreementRuleSettings : RuleSettings, IAgreementChangesRuleBehavior
{
    /// <inheritdoc/>
    public Func<AgreementCandidate, IEnumerable<string>> CheckAgreement { get; init; } = static _ => Array.Empty<string>();

    /// <inheritdoc/>
    public bool BilateralAgreementsEnabled { get; init; } = true;
}

/// <summary>
/// Implemented by any rule that says what the supplementary data of a message may hold, which the message cannot tell (the information is "about a transaction"; the use of the component is "approved by a SEG").
/// The caller judges each block.
/// </summary>
public interface ISupplementaryDataChangesRuleBehavior
{
    /// <summary>
    /// Judges a block of supplementary data (<see cref="SupplementaryDataCandidate"/>), once for each block of the message the rule is about, and returns the errors it finds in it, as the text of each. A block
    /// with no error returns nothing and passes; each text returned is a failure of the rule. The default returns nothing, so that a rule of this kind fails only where the caller has a judgement to make
    /// (set it in the updater of the message, <see cref="IsoValidationContext.UpdateContextForMessage"/>, or for every such rule with <see cref="IsoValidationContext.WithSupplementaryDataCheck"/>).
    /// </summary>
    Func<SupplementaryDataCandidate, IEnumerable<string>> CheckSupplementaryData { get; init; }
}

/// <summary>The settings of a rule that leaves the judgement of a block of supplementary data to the caller.</summary>
public record SupplementaryDataRuleSettings : RuleSettings, ISupplementaryDataChangesRuleBehavior
{
    /// <inheritdoc/>
    public Func<SupplementaryDataCandidate, IEnumerable<string>> CheckSupplementaryData { get; init; } = static _ => Array.Empty<string>();
}

/// <summary>
/// Implemented by the settings of every rule (the base <see cref="RuleSettings"/>) so that any rule that the message cannot decide: it is vague, or subjective, or depends on what only the caller knows (a meaning, another message, an agreement, a role).
/// The fallback for every such rule is the caller: it is given the object being examined and says what is wrong with it.
/// </summary>
public interface IDelegatedRuleChangesRuleBehavior
{
    /// <summary>
    /// Judges the object a rule is about (<see cref="DelegatedRuleCandidate"/>: the rule and its text, the object being examined and the object that holds it) and returns the violations it finds, as the text of
    /// each. Each text is a failure of the rule; an empty result is a pass. The default is an empty array, so that a rule of this kind fails only where the caller has a judgement to make (set it in the
    /// updater of the message, <see cref="IsoValidationContext.UpdateContextForMessage"/>, or for every such rule with <see cref="IsoValidationContext.WithRuleJudgement"/>).
    /// </summary>
    Func<DelegatedRuleCandidate, IEnumerable<string>> JudgeRule { get; init; }
}

/// <summary>Implemented by the settings of a guideline of the specification (advice, not a condition): the caller says where the data departs from it.</summary>
public interface IGuidelineChangesRuleBehavior
{
    /// <summary>
    /// Examines the object a guideline is about (<see cref="GuidelineCandidate"/>) and returns the ways it departs from the guideline. Each is a failure of the rule, whose severity is the
    /// setting of the rule (a warning by default: a message that departs from a guideline is not invalid). The default is an empty array.
    /// </summary>
    Func<GuidelineCandidate, IEnumerable<GuidelineViolation>> CheckGuideline { get; init; }
}

/// <summary>The settings of a guideline: a warning by default.</summary>
public record GuidelineRuleSettings : RuleSettings, IGuidelineChangesRuleBehavior
{
    /// <summary>The default severity of a departure from a guideline is <see cref="RuleSeverity.Warning"/>.</summary>
    public GuidelineRuleSettings() => Severity = RuleSeverity.Warning;
}
