// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Text.RegularExpressions;
using BeneficialStrategies.Iso20022.Framework;
using BeneficialStrategies.Iso20022.Messages.Validation.Components;
using FluentValidation;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// <c>validator.DescribeRules()</c>: what a validator enforces, found by reflection on the validator and the types it validates. The counts of <c>docs/MessageCoverage.md</c> are proved here: they are
/// written by a script that reads the sources, and these tests read the compiled validators, so a count that the two do not agree on fails.
/// </summary>
public class DescribeRulesTests(Xunit.Abstractions.ITestOutputHelper output)
{
    private static IReadOnlyList<EnforcedRule> Header() => new Header31Validator().DescribeRules();

    [Fact]
    public void AComponent_ListsWhatItsMembersRequire_InTheOrderOfTheMembers()
    {
        var rows = Header();
        foreach (var r in rows.Take(12)) output.WriteLine($"{r.ReadablePath} | {r.EnforcedBy} | {r.Kind} | {r.Description}");

        bool Has(string path, EnforcedKind kind, string description) => rows.Any(r => r.Path == path && r.Kind == kind && r.Description == description);
        Assert.True(Has("MessageFunction", EnforcedKind.Required, "is required"));
        Assert.True(Has("MessageFunction.Function", EnforcedKind.Required, "is not enforced as required: an unset code reads as the first code of the set"));
        Assert.Contains(rows, r => r.Path == "MessageFunction.Function" && r.Kind == EnforcedKind.CodeSet && r.Description.StartsWith("is one of the 37 values"));
        Assert.True(Has("MessageFunction.ATMServiceCode", EnforcedKind.Length, "is 1–35 characters"));
        Assert.True(Has("MessageFunction.HostServiceCode", EnforcedKind.Length, "is 1–35 characters"));
        Assert.True(Has("ProtocolVersion", EnforcedKind.Required, "is required"));
        Assert.True(Has("ProtocolVersion", EnforcedKind.Length, "is 1–6 characters"));
    }

    [Fact]
    public void ARowSaysWhatEnforcesIt_AndTheCodesAreListed()
    {
        var rows = Header();

        Assert.All(rows.Where(r => r.Kind == EnforcedKind.Required && r.Status == EnforcementStatus.Enforced), r => Assert.Equal(EnforcedBy.Validator, r.EnforcedBy));
        Assert.All(rows.Where(r => r.Kind is EnforcedKind.Length or EnforcedKind.CodeSet), r => Assert.Equal(EnforcedBy.TypeSystem, r.EnforcedBy));
        var codes = rows.Single(r => r.Path == "MessageFunction.Function" && r.Kind == EnforcedKind.CodeSet);
        Assert.Equal(37, codes.AllowedValues.Count);
        Assert.Contains("BALN", codes.AllowedValues);
    }

    [Fact]
    public void ThePathIsAlsoWrittenInTheNamesOfTheSpecification()
    {
        var row = Header().First(r => r.Path == "MessageFunction.ATMServiceCode");

        Assert.Equal("Message Function › ATM Service Code", row.ReadablePath);
        Assert.Equal("ATMServiceCode", row.Property);
        Assert.Equal("ATMMessageFunction2", row.DeclaringType);
    }

    [Fact]
    public void ACollectionIsListedOnce_AndItsLimitsAreRows()
    {
        var rows = new pain.CustomerCreditTransferInitiationV13Validator().DescribeRules();

        Assert.Contains(rows, r => r.Path == "PaymentInformation" && r.Kind == EnforcedKind.ItemCount && r.Description == "has at least 1 item");
        Assert.Contains(rows, r => r.Path == "GroupHeader.Authorisation" && r.Kind == EnforcedKind.ItemCount && r.Description == "has at most 2 items");
        Assert.DoesNotContain(rows, r => r.Path.Contains("[0]"));
    }

    [Fact]
    public void AChoiceListsEveryVariant()
    {
        var rows = new pain.CustomerCreditTransferInitiationV13Validator().DescribeRules();

        var choice = rows.First(r => r.Path == "GroupHeader.Authorisation" && r.Kind == EnforcedKind.Choice);
        Assert.Equal("exactly one of: Code, Proprietary", choice.Description);
        Assert.Contains(rows, r => r.Path == "GroupHeader.Authorisation.Code.Value");
        Assert.Contains(rows, r => r.Path == "GroupHeader.Authorisation.Proprietary.Value" && r.Kind == EnforcedKind.Length);
    }

    [Fact]
    public void ARuleOfTheSpecification_IsNamed_AndOneThatCannotBeCheckedSaysWhy()
    {
        var rows = new pain.CustomerCreditTransferInitiationV13Validator().DescribeRules();

        var checkedRule = rows.First(r => r.Kind == EnforcedKind.SpecificationRule && r.Status == EnforcementStatus.Enforced);
        Assert.False(string.IsNullOrEmpty(checkedRule.RuleName));
        Assert.EndsWith("Rule", checkedRule.RuleName);
        Assert.False(string.IsNullOrEmpty(checkedRule.Description));
        var unchecked_ = rows.First(r => r.Kind == EnforcedKind.SpecificationRule && r.Status != EnforcementStatus.Enforced);
        Assert.False(string.IsNullOrEmpty(unchecked_.Reason));
    }

    [Fact]
    public void ARequiredCode_ThatTheValidatorCannotTellIsUnset_IsSaidToBeNotEnforced()
    {
        var row = Header().First(r => r.Path == "MessageFunction.Function" && r.Status == EnforcementStatus.NotEnforced);

        Assert.Equal(EnforcedKind.Required, row.Kind);
        Assert.Contains("first code", row.Description);
    }

    // ── in a context ──
    private static IReadOnlyList<EnforcedRule> Statement(IsoValidationContext iso) => new camt.BankToCustomerStatementV10Validator().DescribeRules(iso);

    [Fact]
    public void InTheDefaultContext_ADelegatedRuleIsNotSupplied_AndAGuidelineIsAWarning()
    {
        var rows = Statement(IsoValidationContext.Default);

        Assert.All(rows.Where(r => r.Status == EnforcementStatus.Delegated), r => Assert.False(r.CallerSupplied));
        var guideline = rows.First(r => r.Guideline);
        Assert.Equal(RuleSeverity.Warning, guideline.Severity);
        Assert.Equal(RuleSeverity.Error, rows.First(r => r.Status == EnforcementStatus.Delegated && !r.Guideline).Severity);
    }

    [Fact]
    public void WhereTheCallerSuppliesTheDelegate_TheRulesItJudgesAreSaidToBeSupplied()
    {
        var rows = Statement(IsoValidationContext.Default.WithRuleJudgement(_ => []));

        Assert.All(rows.Where(r => r.Status == EnforcementStatus.Delegated && !r.Guideline), r => Assert.True(r.CallerSupplied));
        Assert.All(rows.Where(r => r.Guideline), r => Assert.False(r.CallerSupplied));
    }

    [Fact]
    public void ARuleTurnedOff_IsSaidToBeTurnedOff()
    {
        var rows = Statement(IsoValidationContext.Default.SetAllSeverity(RuleSeverity.None));

        Assert.Contains(rows, r => r.Status == EnforcementStatus.TurnedOff);
        Assert.All(rows.Where(r => r.Severity == RuleSeverity.None), r => Assert.Equal(EnforcementStatus.TurnedOff, r.Status));
        Assert.DoesNotContain(rows, r => r.Status == EnforcementStatus.Delegated);  // every delegated rule has a setting, so every one is off
        Assert.Contains(rows, r => r.Kind == EnforcedKind.Required && r.Status == EnforcementStatus.Enforced);  // what the types and the validators require is not a rule that can be turned off
    }

    [Fact]
    public void TheValidationsOfTheCaller_AreListed()
    {
        var rows = Statement(IsoValidationContext.Default.WithCustomValidations(new InlineValidator<object>()));

        var custom = Assert.Single(rows, r => r.EnforcedBy == EnforcedBy.CustomValidation);
        Assert.Equal("InlineValidator`1", custom.RuleName);
        Assert.Contains("supplied by the caller", custom.Description);
    }

    // ── the published counts ──
    private static string DocsFolder()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "docs", "coverage"))) dir = dir.Parent;
        return dir is null ? throw new InvalidOperationException("docs/coverage was not found") : Path.Combine(dir.FullName, "docs", "coverage");
    }

    private static readonly Regex Line = new(@"^\| ✅ \| (?:\[)?`(?<id>[a-z]{4}\.\d{3}\.\d{3}\.\d{2})`.*? \| (?<checks>[\d,]+) \| (?<rules>[\d,]+) \| (?<delegated>[\d,]+) \| (?<gaps>[\d,]+) \|$", RegexOptions.Compiled);

    [Fact]
    public void TheCountsOfTheCoveragePages_AreWhatTheCompiledValidatorsEnforce()
    {
        var validators = AssemblyScanner.FindValidatorsInAssemblyContaining<AssemblyMarker>()
            .Select(r => (Type: r.InterfaceType.GetGenericArguments()[0], r.ValidatorType))
            .Select(x => (x.ValidatorType, Message: IsoMessageAttribute.Find(x.Type)))
            .Where(x => x.Message is not null)
            .GroupBy(x => x.Message!.IsoIdentifier)
            .ToDictionary(g => g.Key, g => g.First().ValidatorType);

        var messages = new List<(string Id, (int Checks, int Rules, int Delegated, int Gaps) Published)>();
        foreach (var file in Directory.EnumerateFiles(DocsFolder(), "*.md").Where(f => Path.GetFileName(f).Length == 7))
            foreach (var line in File.ReadLines(file))
                if (Line.Match(line) is { Success: true } m)
                    messages.Add((m.Groups["id"].Value, (Number(m, "checks"), Number(m, "rules"), Number(m, "delegated"), Number(m, "gaps"))));

        var disagreements = new System.Collections.Concurrent.ConcurrentBag<string>();
        Parallel.ForEach(messages, new ParallelOptions { MaxDegreeOfParallelism = 4 }, message =>
        {
            var rows = ((IValidator)Activator.CreateInstance(validators[message.Id])!).DescribeRules();
            var found = (
                Checks: rows.Count(r => r.Status == EnforcementStatus.Enforced),
                Rules: rows.Count(r => r.Status == EnforcementStatus.Enforced && r.Kind == EnforcedKind.SpecificationRule),
                Delegated: rows.Count(r => r.Status == EnforcementStatus.Delegated),
                Gaps: rows.Count(r => r.Status == EnforcementStatus.NotEnforced));
            if (found != message.Published) disagreements.Add($"{message.Id}: published {message.Published}, enforced {found}");
        });
        var checkedMessages = messages.Count;
        Assert.True(checkedMessages >= 3300, $"only {checkedMessages} messages were found in the pages");
        Assert.True(disagreements.Count == 0, $"{disagreements.Count} of {checkedMessages} messages disagree:\n" + string.Join("\n", disagreements.OrderBy(d => d).Take(25)));
    }

    private static int Number(Match m, string group) => int.Parse(m.Groups[group].Value.Replace(",", ""), System.Globalization.CultureInfo.InvariantCulture);
}
