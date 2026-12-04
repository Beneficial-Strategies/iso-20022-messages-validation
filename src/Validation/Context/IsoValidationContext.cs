// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using FluentValidation;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// The state that the rules of the specification read at run time and that is not in the message itself. <b>There is one member for each rule that has something to control, named exactly
/// as the rule is in the specification</b> (<c>iso.CoexistenceCharacterSetXRule</c>), and it is the only place that rule reads: the <c>ErrorCode</c> of a failure is the name of the member
/// that controls it. The interfaces that its settings implement say what can be set: <see cref="ISeverityChangesRuleBehavior"/> (the severity: error, warning, or
/// <see cref="RuleSeverity.None"/>, which turns the rule off) and, for the rules that read them, whether the coexistence with ISO 15022 is in force, what makes two occurrences the same,
/// which misplaced values are reported. A rule that has nothing to control has no member. The generated <c>SetAllSeverity</c>, <c>WithCoexistence</c>, <c>WithOccurrenceKey</c>, <c>WithMisplacedValueFilter</c> (one for each capability a rule's settings implement) and <see cref="WithRules"/>
/// change many rules at once, and one rule can be changed by its own member. The members are in the generated file <c>IsoValidationContext.RuleMembers.cs</c>. Besides the
/// rules, <see cref="UpdateContextForMessage"/> lets the application make the state for each message from the message.
/// </summary>
/// <remarks>
/// <b>It is not sealed, and must stay that way.</b> The package cannot know every state a rule may need; an application derives from this record for the state that only its own
/// rules read (<c>record CompanyState : IsoValidationContext { ... }</c>), and the conveniences (the generated <c>WithCoexistence</c> and the others) keep the derived type through <c>with</c>.
/// A test (<c>IsoValidationContextTests.TheStateStaysExtensible</c>) fails if it is sealed.
/// <para>
/// It is immutable: a container of the message that needs another value makes a copy with <c>with</c> (a copy is one allocation of the size of the members) and sets it as the scope of its own validation (<see cref="IsoValidationContextExtensions.SetIsoScope"/>). The rules of the
/// children read the nearest scope (<see cref="IsoValidationContextExtensions.Iso"/>). The caller supplies the root state for a call with
/// <see cref="IsoValidationContextExtensions.UseIsoContext{T}"/>; without it, <see cref="Default"/> applies.
/// </para>
/// </remarks>
public partial record IsoValidationContext : ICustomValidationsChangesRuleBehavior, ICustomPropertiesChangesRuleBehavior
{
    /// <summary>The state when the caller supplies none: the period of coexistence is not in force, and every misplaced value is reported.</summary>
    public static IsoValidationContext Default { get; } = new();

    /// <summary>The settings of the rule of the specification named <paramref name="name"/> (its <c>ErrorCode</c>), as the member of that name has them.</summary>
    /// <exception cref="ArgumentException">The rule has no settings: there is no member of that name.</exception>
    public RuleSettings Rule(string name) =>
        SettingsOf(name) ?? throw new ArgumentException($"The rule '{name}' has no settings: no member of the state has that name.", nameof(name));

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

    /// <inheritdoc/>
    public IEnumerable<IValidator> CustomValidations { get; init; } = [];

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, object?> CustomProperties { get; init; } = NoProperties.Value;

    // in a class of its own so that it is made when first read, whatever order the static members of the state are initialised in (Default makes an instance)
    private static class NoProperties
    {
        internal static readonly IReadOnlyDictionary<string, object?> Value = new Dictionary<string, object?>(0, StringComparer.Ordinal);
    }

    /// <summary>
    /// A copy of the state with the property <paramref name="name"/> set to <paramref name="value"/> (a property of the same name is replaced), for the updater of the message to return. The state
    /// is never changed, so what one message's updater sets is not seen by another message: the copy is made for that message and read by its rules and custom validations only. Put what the
    /// custom validations of the message need to branch on: a value of your own type (a record is best, for it is immutable too) that they read with <see cref="GetCustomProperty{T}"/>.
    /// </summary>
    public IsoValidationContext SetCustomProperty<T>(string name, T value)
    {
        if (string.IsNullOrEmpty(name)) throw new ArgumentException("A custom property has a name.", nameof(name));
        var copy = new Dictionary<string, object?>(CustomProperties.Count + 1, StringComparer.Ordinal);
        foreach (var property in CustomProperties) copy[property.Key] = property.Value;
        copy[name] = value;
        return this with { CustomProperties = copy };
    }

    /// <inheritdoc/>
    public T? GetCustomProperty<T>(string name) => TryGetCustomProperty<T>(name, out var value) ? value : default;

    /// <inheritdoc/>
    public bool TryGetCustomProperty<T>(string name, out T? value)
    {
        if (name is not null && CustomProperties.TryGetValue(name, out var stored) && stored is T typed)
        {
            value = typed;
            return true;
        }
        value = default;
        return false;
    }

    /// <summary>A copy that also runs <paramref name="validators"/> for each message (<see cref="ICustomValidationsChangesRuleBehavior.CustomValidations"/>), after those that were added before.</summary>
    public IsoValidationContext WithCustomValidations(params IValidator[] validators)
    {
        if (validators is null) throw new ArgumentNullException(nameof(validators));
        return this with { CustomValidations = CustomValidations.Concat(validators).ToArray() };
    }

}

/// <summary>
/// A value in an <c>Additional…</c> free text that looks like a value with a field of its own, as <see cref="MisplacedValueRuleSettings.ReportMisplacedValue"/> is asked about it.
/// It carries no text of the message. Like the context, it is not sealed.
/// </summary>
/// <param name="SimpleType">The name of the type the value looks like (<c>BICFIIdentifier</c>, <c>IBAN2007Identifier</c>, <c>LEIIdentifier</c>, ...).</param>
/// <param name="AdditionalProperty">The member of the free text that holds it (<c>AdditionalReasonInformation</c>).</param>
/// <param name="TargetProperty">The member next to it where the value belongs (<c>Destination</c>).</param>
public record MisplacedValueCandidate(string SimpleType, string AdditionalProperty, string TargetProperty);

/// <summary>What <see cref="OccurrenceRuleSettings.OccurrenceKey"/> is asked for.</summary>
public enum OccurrenceKind
{
    /// <summary>An item that a rule counts as an occurrence ("a single occurrence of A or B"): the key says which occurrence it is.</summary>
    Occurrence,

    /// <summary>A value that a rule compares with the others ("all different"): the key says which value it is.</summary>
    Value,
}

/// <summary>An item of a collection that a rule counts or compares, as <see cref="OccurrenceRuleSettings.OccurrenceKey"/> is asked about it. Like the context, it is not sealed.</summary>
/// <param name="Rule">The name of the rule.</param>
/// <param name="Collection">The member of the collection (<c>WithholdingTaxRate</c>).</param>
/// <param name="Kind">Whether the item is counted as an occurrence or compared as a value.</param>
/// <param name="Item">The item: the variant of the choice that the rule named, or the value compared.</param>
public record OccurrenceCandidate(string Rule, string Collection, OccurrenceKind Kind, object Item);

/// <summary>
/// An element in use whose use the specification says must be agreed, as <see cref="IAgreementChangesRuleBehavior.CheckAgreement"/> is asked about it. It carries no text of the message.
/// Like the context, it is not sealed.
/// </summary>
/// <param name="Rule">The name of the rule (<c>InvestorCapacityRule</c>), which is also the member of the context that holds its settings.</param>
/// <param name="Type">The name of the type that holds the element (<c>SecuritiesTradeDetails1</c>).</param>
/// <param name="Element">The member that is in use (<c>InvestorCapacity</c>).</param>
/// <param name="Value">What the message provides there (a code, a collection of them, a component): the caller checks it against the agreement.</param>
public record AgreementCandidate(string Rule, string Type, string Element, object? Value = null);

/// <summary>
/// A block of supplementary data that a rule of the specification leaves to the caller to judge (it may not be used for information about a transaction, a party or a benchmark, or without the approval of
/// a standards evaluation group), as <see cref="ISupplementaryDataChangesRuleBehavior.CheckSupplementaryData"/> is given it. Like the context, it is not sealed.
/// </summary>
/// <param name="Rule">The name of the rule (<c>SupplementaryDataRule</c>), which is also the member of the context that holds its settings.</param>
/// <param name="Type">The name of the type that holds the block (<c>BankToCustomerStatementV10</c>), or of the block itself when the rule is about the component (<c>SupplementaryData1</c>).</param>
/// <param name="Block">The block of supplementary data, the <c>ISupplementaryData1</c> of the message: the caller reads its <c>PlaceAndName</c> and its <c>Envelope</c>.</param>
public record SupplementaryDataCandidate(string Rule, string Type, ISupplementaryData1 Block);

/// <summary>
/// An object that a rule of the specification leaves to the caller to judge, as <see cref="IDelegatedRuleChangesRuleBehavior.JudgeRule"/> is given it. Like the context, it is not sealed.
/// </summary>
/// <param name="Rule">The name of the rule, which is also the member of the context that holds its settings.</param>
/// <param name="Text">The text of the rule in the specification.</param>
/// <param name="Type">The name of the type that carries the rule (<c>SettlementDetails43</c>).</param>
/// <param name="Data">The object being examined: the instance of that type.</param>
/// <param name="Container">The object that holds <paramref name="Data"/> (the component above it, or the message), or <see langword="null"/> when it is the message.</param>
public record DelegatedRuleCandidate(string Rule, string Text, string Type, object Data, object? Container);

/// <summary>An object that a guideline of the specification is about, as <see cref="IGuidelineChangesRuleBehavior.CheckGuideline"/> is given it.</summary>
/// <param name="Rule">The name of the guideline, which is also the member of the context that holds its settings.</param>
/// <param name="Text">The text of the guideline in the specification.</param>
/// <param name="Type">The name of the type that carries the guideline.</param>
/// <param name="Data">The object being examined: the instance of that type.</param>
/// <param name="Container">The object that holds <paramref name="Data"/>, or <see langword="null"/> when it is the message.</param>
public record GuidelineCandidate(string Rule, string Text, string Type, object Data, object? Container);

/// <summary>A way the data departs from a guideline.</summary>
/// <param name="Message">What departs from the guideline.</param>
/// <param name="Property">The member of the examined object it concerns, if any (<c>Narrative</c>); the failure names it.</param>
public record GuidelineViolation(string Message, string? Property = null);
