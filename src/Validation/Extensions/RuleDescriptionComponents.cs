// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using FluentValidation.Validators;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// A rule of the specification that a validator checks. The generated validators carry one of these for each, so that the validator can tell what it enforces
/// (<see cref="ValidatorDescriptionExtensions.DescribeRules(FluentValidation.IValidator)"/>): a rule is a lambda, which reflection cannot read.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class SpecificationRuleAttribute(string name, string text) : Attribute
{
    /// <summary>The name of the rule in the specification (<c>InstructedAgentRule</c>).</summary>
    public string Name { get; } = name;

    /// <summary>The text of the rule in the specification.</summary>
    public string Text { get; } = text;
}

/// <summary>A rule of the specification that this validator does not check, and why (it depends on an agreement, on another message, on a meaning).</summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class UncheckedSpecificationRuleAttribute(string name, string text, string reason) : Attribute
{
    /// <summary>The name of the rule in the specification.</summary>
    public string Name { get; } = name;

    /// <summary>The text of the rule in the specification.</summary>
    public string Text { get; } = text;

    /// <summary>Why it cannot be checked on the message (<c>docs/KnownRuleChallenges.md</c>).</summary>
    public string Reason { get; } = reason;
}

/// <summary>
/// A rule of the specification, or a guideline, that the message cannot decide and this validator leaves to the caller: the object is given to a delegate of the validation context
/// (<see cref="IDelegatedRuleChangesRuleBehavior"/>, <see cref="IGuidelineChangesRuleBehavior"/>), which returns what is wrong with it. It enforces nothing until the caller supplies one.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class DelegatedSpecificationRuleAttribute(string name, string text, string reason, bool guideline = false) : Attribute
{
    /// <summary>The name of the rule in the specification.</summary>
    public string Name { get; } = name;

    /// <summary>The text of the rule in the specification.</summary>
    public string Text { get; } = text;

    /// <summary>Why the message cannot decide it (<c>docs/KnownRuleChallenges.md</c>).</summary>
    public string Reason { get; } = reason;

    /// <summary>It is a guideline (advice), not a rule.</summary>
    public bool Guideline { get; } = guideline;
}

/// <summary>The member of a value type is not its default value (an unset value of a primitive or an external code). A component of a rule of its own, so that the rule can be described.</summary>
public sealed class NotDefaultValuePropertyValidator<T, TProperty> : PropertyValidator<T, TProperty>
    where TProperty : struct
{
    /// <inheritdoc/>
    public override string Name => "NotDefaultValueValidator";

    /// <inheritdoc/>
    public override bool IsValid(FluentValidation.ValidationContext<T> context, TProperty value) => !EqualityComparer<TProperty>.Default.Equals(value, default);

    /// <inheritdoc/>
    protected override string GetDefaultMessageTemplate(string errorCode) => "'{PropertyName}' must not be empty.";
}

/// <summary>The number of items of a collection is at least <see cref="Min"/> and at most <see cref="Max"/> (an absent collection has none: it passes a maximum, and fails a minimum).</summary>
public sealed class ItemCountPropertyValidator<T, TItem>(int? min, int? max) : PropertyValidator<T, IEnumerable<TItem>>
{
    /// <summary>The fewest items, if the rule has a minimum.</summary>
    public int? Min { get; } = min;

    /// <summary>The most items, if the rule has a maximum.</summary>
    public int? Max { get; } = max;

    /// <inheritdoc/>
    public override string Name => "ItemCountValidator";

    /// <inheritdoc/>
    public override bool IsValid(FluentValidation.ValidationContext<T> context, IEnumerable<TItem> value)
    {
        if (value is null) return Min is null;
        var count = value.Count();
        return (Min is null || count >= Min) && (Max is null || count <= Max);
    }

    /// <inheritdoc/>
    protected override string GetDefaultMessageTemplate(string errorCode) => "'{PropertyName}' has the wrong number of items.";
}

/// <summary>Rules on the number of items of a collection that a description can read.</summary>
public static class ItemCountRuleExtensions
{
    /// <summary>The collection has at least <paramref name="min"/> items.</summary>
    public static IRuleBuilderOptions<T, IEnumerable<TItem>> MinimumItems<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>> rule, int min) =>
        rule.SetValidator(new ItemCountPropertyValidator<T, TItem>(min, null));

    /// <summary>The collection has at most <paramref name="max"/> items.</summary>
    public static IRuleBuilderOptions<T, IEnumerable<TItem>> MaximumItems<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>> rule, int max) =>
        rule.SetValidator(new ItemCountPropertyValidator<T, TItem>(null, max));
}
