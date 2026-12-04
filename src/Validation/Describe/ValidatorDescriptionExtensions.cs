// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Collections;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Runtime.Serialization;
using FluentValidation.Validators;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>Answers "what do you validate?": the rules a validator enforces, found by reflection alone, on a validator that is already made.</summary>
public static class ValidatorDescriptionExtensions
{
    /// <summary>
    /// Every rule enforced on what <paramref name="validator"/> validates, however deep, one row for each, in the order of the members. It reads the validator (its rules, and the validators it holds
    /// for the members that are components and choices: the ones it was made with, not new ones) and the types of what it validates (the lengths, formats and code sets the types enforce), and the
    /// attributes the generated validators carry for the rules of the specification. A choice lists every variant: an instance has one, and each is enforced when it is. A collection is listed once,
    /// as for one item, and a component that contains itself is not walked again. No data is read and nothing is validated: it is meant to be called seldom, for one validator, to show a person
    /// what is checked, and to prove the counts that are published.
    /// </summary>
    /// <param name="validator">A validator of a message, a component or a choice.</param>
    /// <returns>The rules, in order.</returns>
    public static IReadOnlyList<EnforcedRule> DescribeRules(this IValidator validator)
    {
        if (validator is null) throw new ArgumentNullException(nameof(validator));
        var validated = RuleDescriber.ValidatedType(validator);
        var rows = new List<EnforcedRule>();
        new RuleDescriber(rows).Walk(validator, validated, string.Empty, string.Empty, [validated]);
        return rows;
    }

    /// <summary>
    /// What <paramref name="validator"/> enforces in the context <paramref name="iso"/>: the rows of <see cref="DescribeRules(IValidator)"/> with what the context says of each rule: its severity
    /// (<see cref="EnforcedRule.Severity"/>), whether it is turned off (<see cref="EnforcementStatus.TurnedOff"/>), whether the caller supplied the delegate that a delegated rule calls
    /// (<see cref="EnforcedRule.CallerSupplied"/>), and a row for each validation the caller supplied (<see cref="IsoValidationContext.CustomValidations"/>). The context is not used to validate anything:
    /// a context that a message updater changes for each message is described as it is given.
    /// </summary>
    /// <param name="validator">A validator of a message, a component or a choice.</param>
    /// <param name="iso">The context to describe the validator in, for example <see cref="IsoValidationContext.Default"/> or the one the caller configured.</param>
    /// <returns>The rules, in order, then the validations of the caller.</returns>
    public static IReadOnlyList<EnforcedRule> DescribeRules(this IValidator validator, IsoValidationContext iso)
    {
        if (iso is null) throw new ArgumentNullException(nameof(iso));
        var plain = new RuleSettings();
        var rows = new List<EnforcedRule>();
        foreach (var row in validator.DescribeRules())
        {
            if (row.RuleName is null) { rows.Add(row); continue; }
            var settings = iso.SettingsOf(row.RuleName);
            var severity = settings?.Severity ?? RuleSeverity.Error;
            var described = row with { Severity = severity };
            if (severity == RuleSeverity.None) described = described with { Status = EnforcementStatus.TurnedOff };
            else if (row.Status == EnforcementStatus.Delegated && settings is not null)
                described = described with { CallerSupplied = row.Guideline ? settings.CheckGuideline != plain.CheckGuideline : settings.JudgeRule != plain.JudgeRule };
            rows.Add(described);
        }
        foreach (var custom in iso.CustomValidations ?? [])
        {
            var count = custom.CreateDescriptor().Rules.Count();
            rows.Add(new EnforcedRule
            {
                DeclaringType = custom.GetType().Name, EnforcedBy = EnforcedBy.CustomValidation, Kind = EnforcedKind.CustomValidation, RuleName = custom.GetType().Name,
                Description = $"a validation supplied by the caller, with {count} rule{(count == 1 ? string.Empty : "s")}", Status = EnforcementStatus.Enforced,
            });
        }
        return rows;
    }
}

internal sealed class RuleDescriber(List<EnforcedRule> rows)
{
    private const BindingFlags Statics = BindingFlags.Public | BindingFlags.Static;

    /// <summary>The type a validator validates (<c>T</c> of <c>IValidator&lt;T&gt;</c>).</summary>
    internal static Type ValidatedType(IValidator validator)
    {
        for (var type = validator.GetType(); type is not null; type = type.BaseType!)
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(AbstractValidator<>)) return type.GetGenericArguments()[0];
        var generic = validator.GetType().GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>));
        return generic?.GetGenericArguments()[0] ?? throw new ArgumentException("The validator does not validate a type.", nameof(validator));
    }

    private static bool IsModelType(Type type) =>
        type.IsInterface && (typeof(IIsoComponent).IsAssignableFrom(type) || typeof(IIsoChoice).IsAssignableFrom(type) || typeof(IIsoChoiceVariant).IsAssignableFrom(type) || typeof(IOuterRecord).IsAssignableFrom(type));

    internal void Walk(IValidator validator, Type validated, string path, string readable, HashSet<Type> stack)
    {
        var descriptor = validator.CreateDescriptor();
        var ownerName = OwnerName(validated);

        foreach (var rule in validator.GetType().GetCustomAttributes<SpecificationRuleAttribute>(false))
            rows.Add(new EnforcedRule
            {
                Path = path, ReadablePath = readable, DeclaringType = ownerName, EnforcedBy = EnforcedBy.SpecificationRule, Kind = EnforcedKind.SpecificationRule,
                RuleName = rule.Name, Description = rule.Text, Status = EnforcementStatus.Enforced,
            });
        foreach (var rule in validator.GetType().GetCustomAttributes<UncheckedSpecificationRuleAttribute>(false))
            rows.Add(new EnforcedRule
            {
                Path = path, ReadablePath = readable, DeclaringType = ownerName, EnforcedBy = EnforcedBy.SpecificationRule, Kind = EnforcedKind.SpecificationRule,
                RuleName = rule.Name, Description = rule.Text, Status = EnforcementStatus.NotEnforced, Reason = rule.Reason,
            });

        foreach (var rule in validator.GetType().GetCustomAttributes<DelegatedSpecificationRuleAttribute>(false))
            rows.Add(new EnforcedRule
            {
                Path = path, ReadablePath = readable, DeclaringType = ownerName, EnforcedBy = EnforcedBy.SpecificationRule, Kind = EnforcedKind.SpecificationRule,
                RuleName = rule.Name, Description = rule.Text, Status = EnforcementStatus.Delegated, Reason = rule.Reason, Guideline = rule.Guideline,
            });

        if (typeof(IIsoChoice).IsAssignableFrom(validated) && !typeof(IIsoChoiceVariant).IsAssignableFrom(validated))
        {
            WalkChoice(descriptor, validated, path, readable, stack);
            return;
        }

        foreach (var property in validated.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            WalkMember(descriptor, validated, property, path, readable, stack);
    }

    private void WalkChoice(FluentValidation.IValidatorDescriptor descriptor, Type choice, string path, string readable, HashSet<Type> stack)
    {
        var variants = new List<(Type Type, IValidator Validator)>();
        foreach (var rule in descriptor.Rules)
            foreach (var component in rule.Components)
                if (Child(component.Validator) is { } child)
                    variants.Add((ValidatedType(child), child));
        rows.Add(new EnforcedRule
        {
            Path = path, ReadablePath = readable, DeclaringType = Name(choice), EnforcedBy = EnforcedBy.Validator, Kind = EnforcedKind.Choice,
            Description = "exactly one of: " + string.Join(", ", variants.Select(v => Name(v.Type))), Status = EnforcementStatus.Enforced,
        });
        foreach (var (type, validator) in variants)
        {
            var name = Name(type);
            Walk(validator, type, Join(path, name), JoinReadable(readable, Display(type) ?? name), stack);
        }
    }

    private void WalkMember(FluentValidation.IValidatorDescriptor descriptor, Type owner, PropertyInfo property, string path, string readable, HashSet<Type> stack)
    {
        var name = property.Name;
        var here = Join(path, name);
        var hereReadable = JoinReadable(readable, property.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName ?? name);
        var ownerName = OwnerName(owner);
        var propertyType = property.PropertyType;
        var isCollection = propertyType != typeof(string) && !typeof(IIsoSimpleType).IsAssignableFrom(propertyType) && typeof(IEnumerable).IsAssignableFrom(propertyType) && propertyType.IsGenericType;
        var itemType = isCollection ? propertyType.GetGenericArguments()[0] : propertyType;
        var underlying = Nullable.GetUnderlyingType(itemType) ?? itemType;

        EnforcedRule Row(EnforcedBy by, EnforcedKind kind, string description, bool conditional = false, EnforcementStatus status = EnforcementStatus.Enforced, string? reason = null, IReadOnlyList<string>? allowed = null) =>
            new()
            {
                Path = here, ReadablePath = hereReadable, Property = name, DeclaringType = ownerName, EnforcedBy = by, Kind = kind, Description = description,
                Conditional = conditional, Status = status, Reason = reason, AllowedValues = allowed ?? [],
            };

        // what the validator says of the member
        var required = false;
        int? min = null, max = null;
        var conditional = false;
        IValidator? child = null;
        foreach (var rule in descriptor.Rules.Where(r => r.PropertyName == name))
        {
            conditional |= rule.HasCondition;
            foreach (var component in rule.Components)
            {
                switch (component.Validator)
                {
                    case INotNullValidator or INotEmptyValidator when !isCollection:
                        required = true;
                        break;
                    case INotEmptyValidator:
                        min = Math.Max(min ?? 0, 1);
                        break;
                    case var v when IsNotDefault(v):
                        required = true;
                        break;
                    case var v when ItemCount(v) is var (lo, hi):
                        min = lo ?? min;
                        max = hi ?? max;
                        break;
                    default:
                        child ??= Child(component.Validator);
                        break;
                }
            }
        }

        // a rule about a member of the member (the currency of an amount: "x.Amount.Currency"), which the validator of this type states for the amount that is there
        foreach (var rule in descriptor.Rules.Where(r => r.PropertyName is { } p && p.StartsWith(name + ".", StringComparison.Ordinal)))
            if (rule.Components.Any(c => c.Validator is INotNullValidator or INotEmptyValidator))
                rows.Add(new EnforcedRule
                {
                    Path = here + rule.PropertyName!.Substring(name.Length), ReadablePath = hereReadable + " \u203a " + rule.PropertyName.Substring(name.Length + 1), Property = rule.PropertyName.Substring(name.Length + 1),
                    DeclaringType = Name(underlying), EnforcedBy = EnforcedBy.Validator, Kind = EnforcedKind.Required, Description = "is required", Conditional = rule.HasCondition, Status = EnforcementStatus.Enforced,
                });

        if (required)
            rows.Add(Row(EnforcedBy.Validator, EnforcedKind.Required, "is required"));
        else if (!isCollection && underlying.IsEnum && Nullable.GetUnderlyingType(itemType) is null)
            rows.Add(Row(EnforcedBy.TypeSystem, EnforcedKind.Required, "is not enforced as required: an unset code reads as the first code of the set", status: EnforcementStatus.NotEnforced, reason: "a code of a code set cannot tell unset from its first value"));
        if (min is { } lowest)
            rows.Add(Row(EnforcedBy.Validator, EnforcedKind.ItemCount, $"has at least {lowest} item{(lowest == 1 ? "" : "s")}", conditional));
        if (max is { } highest)
            rows.Add(Row(EnforcedBy.Validator, EnforcedKind.ItemCount, $"has at most {highest} items", conditional));

        if (IsModelType(underlying))
        {
            if (child is null) return;
            if (stack.Contains(underlying))
                return; // a component that contains itself is walked once
            Walk(child, underlying, here, hereReadable, [.. stack, underlying]);
            return;
        }
        foreach (var row in TypeRows(property, underlying, Row))
            rows.Add(row);
    }

    /// <summary>What the type of a member enforces of its value, found in the type: a code set, a length, a pattern, a number of digits.</summary>
    private static IEnumerable<EnforcedRule> TypeRows(PropertyInfo property, Type type, Func<EnforcedBy, EnforcedKind, string, bool, EnforcementStatus, string?, IReadOnlyList<string>?, EnforcedRule> row)
    {
        EnforcedRule Make(EnforcedKind kind, string text, IReadOnlyList<string>? allowed = null) => row(EnforcedBy.TypeSystem, kind, text, false, EnforcementStatus.Enforced, null, allowed);
        if (type.IsEnum)
        {
            var values = type.GetFields(Statics).Select(f => f.GetCustomAttribute<EnumMemberAttribute>()?.Value ?? f.Name).ToList();
            yield return Make(EnforcedKind.CodeSet, values.Count == 1 ? $"is the only value of {type.Name}" : $"is one of the {values.Count} values of {type.Name}", values);
            yield break;
        }
        if (typeof(IIsoExternalCode).IsAssignableFrom(type))
        {
            yield return Make(EnforcedKind.CodeSet, $"is a code of the external code set {type.Name}");
            yield break;
        }
        var any = false;
        var length = property.GetCustomAttribute<StringLengthAttribute>();
        if (type.Namespace?.StartsWith("BeneficialStrategies.Iso20022", StringComparison.Ordinal) != true)
        {
            // a type of the framework (string, decimal, bool): its own limits are not rules of the model
            if (length is not null) yield return Make(EnforcedKind.Length, length.MinimumLength != length.MaximumLength ? $"is {length.MinimumLength}\u2013{length.MaximumLength} characters" : $"is {length.MaximumLength} characters");
            else yield return Make(EnforcedKind.Format, $"is a valid {Keyword(type)}");
            yield break;
        }
        int? lo = null, hi = null;
        if (length is not null)
        {
            lo = length.MinimumLength;
            hi = length.MaximumLength;
        }
        else
        {
            lo = Constant<int>(type, "MinLength");
            hi = Constant<int>(type, "MaxLength");
        }
        if (hi is not null)
        {
            any = true;
            yield return Make(EnforcedKind.Length, lo != hi ? $"is {lo}–{hi} characters" : $"is {hi} characters");
        }
        if (Has(type, "Pattern") || Has(type, "CorePattern"))
        {
            any = true;
            yield return Make(EnforcedKind.Format, $"matches the pattern of {type.Name}");
        }
        if (Has(type, "AllowedCharacters"))
        {
            any = true;
            yield return Make(EnforcedKind.Format, $"has only the characters {type.Name} allows");
        }
        if (Has(type, "TotalDigits"))
        {
            any = true;
            yield return Make(EnforcedKind.Format, $"has at most {Value(type, "TotalDigits")} digits, {Value(type, "FractionDigits") ?? "0"} after the decimal point");
        }
        var maxValue = Value(type, "MaxValue")?.ToString();
        if ((Has(type, "MinValue") || Has(type, "MaxValue")) && maxValue?.Contains("999999999999999999") != true)
        {
            any = true;
            yield return Make(EnforcedKind.Range, $"is {Value(type, "MinValue")}…{maxValue}");
        }
        if (!any)
            yield return Make(EnforcedKind.Format, $"is a valid {type.Name}");
    }

    private static string Keyword(Type type) =>
        type == typeof(string) ? "string" : type == typeof(decimal) ? "decimal" : type == typeof(bool) ? "boolean" : type == typeof(int) ? "integer" : type == typeof(long) ? "long integer" : type.Name;

    private static bool Has(Type type, string name) => type.GetField(name, Statics) is not null;

    private static object? Value(Type type, string name) =>
        type.GetField(name, Statics) is { } field ? (field.IsLiteral ? field.GetRawConstantValue() : field.GetValue(null)) : null;

    private static T? Constant<T>(Type type, string name)
        where T : struct => Value(type, name) is T value ? value : null;

    private static bool IsNotDefault(IPropertyValidator validator) =>
        validator.GetType() is { IsGenericType: true } type && type.GetGenericTypeDefinition() == typeof(NotDefaultValuePropertyValidator<,>);

    private static (int? Min, int? Max)? ItemCount(IPropertyValidator validator)
    {
        var type = validator.GetType();
        if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(ItemCountPropertyValidator<,>)) return null;
        return ((int?)type.GetProperty("Min")!.GetValue(validator), (int?)type.GetProperty("Max")!.GetValue(validator));
    }

    /// <summary>The validator a rule hands a member to (<c>SetValidator</c>): the one the validator was made with.</summary>
    private static IValidator? Child(IPropertyValidator validator)
    {
        var type = validator.GetType();
        if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(ChildValidatorAdaptor<,>)) return null;
        var context = Activator.CreateInstance(typeof(FluentValidation.ValidationContext<>).MakeGenericType(type.GetGenericArguments()[0]), [null]);
        return type.GetMethod("GetValidator")!.Invoke(validator, [context, null]) as IValidator;
    }

    /// <summary>The type that has a member: a variant of a choice is named with its choice (<c>PaymentScenario1Choice.Code</c>), for <c>Code</c> alone is a variant of many choices.</summary>
    private static string OwnerName(Type type) =>
        typeof(IIsoChoiceVariant).IsAssignableFrom(type) && type.Namespace is { } ns ? ns.Substring(ns.LastIndexOf('.') + 1) + "." + Name(type) : Name(type);

    private static string Name(Type type) => type.Name.Length > 1 && type.Name[0] == 'I' && char.IsUpper(type.Name[1]) ? type.Name.Substring(1) : type.Name;

    private static string? Display(Type type) => type.GetCustomAttribute<IsoDisplayNameAttribute>()?.Name;

    private static string Join(string path, string name) => path.Length == 0 ? name : path + "." + name;

    private static string JoinReadable(string path, string name) => path.Length == 0 ? name : path + " › " + name;
}
