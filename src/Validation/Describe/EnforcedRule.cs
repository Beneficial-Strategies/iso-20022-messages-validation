// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>What enforces a rule.</summary>
public enum EnforcedBy
{
    /// <summary>The type of the member refuses the value when it is made: its length, its characters, its pattern, the codes of its code set.</summary>
    TypeSystem = 0,

    /// <summary>A rule of a validator: a member that is required, the number of items of a collection, the variants of a choice.</summary>
    Validator = 1,

    /// <summary>A rule of the specification that a validator checks, by its name in the specification.</summary>
    SpecificationRule = 2,

    /// <summary>A validation that the caller supplied for the context (<see cref="IsoValidationContext.CustomValidations"/>); only <see cref="ValidatorDescriptionExtensions.DescribeRules(FluentValidation.IValidator, IsoValidationContext)"/> lists it.</summary>
    CustomValidation = 3,
}

/// <summary>What a rule is about.</summary>
public enum EnforcedKind
{
    /// <summary>The member must be present.</summary>
    Required = 0,

    /// <summary>The number of items of a collection.</summary>
    ItemCount = 1,

    /// <summary>The length of a text.</summary>
    Length = 2,

    /// <summary>The characters, pattern or number of digits of a value.</summary>
    Format = 3,

    /// <summary>The value is one of the codes of a code set.</summary>
    CodeSet = 4,

    /// <summary>The lowest or highest value.</summary>
    Range = 5,

    /// <summary>Exactly one of the variants of a choice is present.</summary>
    Choice = 6,

    /// <summary>A rule of the specification, by its name.</summary>
    SpecificationRule = 7,

    /// <summary>A validation supplied by the caller.</summary>
    CustomValidation = 8,
}

/// <summary>Whether a rule is enforced.</summary>
public enum EnforcementStatus
{
    /// <summary>The rule is enforced when the message is validated.</summary>
    Enforced = 0,

    /// <summary>The rule is known and is not enforced: it cannot be checked on the message (a rule of the specification that depends on an agreement, on another message, on a meaning), or the member has no way to tell that it is unset.</summary>
    NotEnforced = 1,

    /// <summary>The rule is not decided by the message: it is given to a delegate of the validation context, and is enforced as far as the caller's delegate enforces it (by default, not at all).</summary>
    Delegated = 2,

    /// <summary>The rule is turned off in the context that was described (<see cref="RuleSeverity.None"/>): it is not checked.</summary>
    TurnedOff = 3,
}

/// <summary>
/// One thing that a validator enforces on an instance of a message or of a component, as <see cref="ValidatorDescriptionExtensions.DescribeRules(FluentValidation.IValidator)"/> finds it by walking the validator
/// and the types of what it validates. It carries no data of any message.
/// </summary>
public sealed record EnforcedRule
{
    /// <summary>The path from what was described to the member, as a property path (<c>Header.MessageFunction.Function</c>); empty for the described object itself.</summary>
    public string Path { get; init; } = string.Empty;

    /// <summary>The same path in the names the specification gives the members (<c>Header › Message Function › Function</c>).</summary>
    public string ReadablePath { get; init; } = string.Empty;

    /// <summary>The member the rule is about, without the path (<c>Function</c>); empty for a rule about the object itself.</summary>
    public string Property { get; init; } = string.Empty;

    /// <summary>The type that has the member (<c>ATMMessageFunction2</c>), as the model names it.</summary>
    public string DeclaringType { get; init; } = string.Empty;

    /// <summary>What enforces it.</summary>
    public EnforcedBy EnforcedBy { get; init; }

    /// <summary>What it is about.</summary>
    public EnforcedKind Kind { get; init; }

    /// <summary>The name of the rule in the specification, for a rule of the specification.</summary>
    public string? RuleName { get; init; }

    /// <summary>The rule in words.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>The codes a member may have, for a code set: the values as they are written in a message.</summary>
    public IReadOnlyList<string> AllowedValues { get; init; } = [];

    /// <summary>Whether the rule is enforced.</summary>
    public EnforcementStatus Status { get; init; }

    /// <summary>Why a rule that is known is not enforced.</summary>
    public string? Reason { get; init; }

    /// <summary>Whether the rule applies only when something else is so (a condition of the validator).</summary>
    public bool Conditional { get; init; }

    /// <summary>The rule is a guideline (advice), not a condition. Set for a rule that is <see cref="EnforcementStatus.Delegated"/>.</summary>
    public bool Guideline { get; init; }

    /// <summary>What a failure of the rule is in the context that was described: an error, a warning. <see langword="null"/> when no context was given.</summary>
    public RuleSeverity? Severity { get; init; }

    /// <summary>Whether the caller supplied the delegate that a rule with the status <see cref="EnforcementStatus.Delegated"/> calls, in the context that was described; <see langword="null"/> when no context was given or the rule is not delegated. Without one, the rule enforces nothing.</summary>
    public bool? CallerSupplied { get; init; }
}
