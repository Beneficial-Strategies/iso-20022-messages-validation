// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using BeneficialStrategies.Iso20022.Messages.Samples;
using FluentValidation.Results;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// Breaks every rule that the validators give to the caller, and every guideline, by setting the context: the delegate of the rule returns a violation, and the validator must report that rule.
/// The rule is found on the validator that carries it (<see cref="DelegatedSpecificationRuleAttribute"/>) and is validated on a minimal sample of what that validator validates, so that a rule on an
/// optional component is reached too.
/// </summary>
public class DelegatedRulesBrokenTests
{
    private static readonly MethodInfo RunMethod = typeof(DelegatedRulesBrokenTests).GetMethod(nameof(Run), BindingFlags.NonPublic | BindingFlags.Static)!;

    private static List<ValidationFailure> Run<T>(IValidator<T> validator, object instance, IsoValidationContext iso) => validator.ValidateWith((T)instance, iso).Errors;

    /// <summary>Every validator that carries a delegated rule, with what it validates, and the rules it carries.</summary>
    private static List<(Type Validated, Type ValidatorType, DelegatedSpecificationRuleAttribute[] Rules)> Carriers() =>
        AssemblyScanner.FindValidatorsInAssemblyContaining<AssemblyMarker>()
            .Select(r => (Validated: r.InterfaceType.GetGenericArguments()[0], r.ValidatorType))
            .Select(x => (x.Validated, x.ValidatorType, Rules: x.ValidatorType.GetCustomAttributes<DelegatedSpecificationRuleAttribute>(false).ToArray()))
            .Where(x => x.Rules.Length > 0)
            .GroupBy(x => x.ValidatorType).Select(g => g.First())
            .ToList();

    /// <summary>Breaks each rule of each carrier in <paramref name="iso"/> and returns the rules that the validator did not report, and how many carriers could not be tried.</summary>
    private static (List<string> NotReported, int NotTried, int Tried, List<ValidationFailure> Reported) Break(IsoValidationContext iso, bool guidelines)
    {
        var notReported = new System.Collections.Concurrent.ConcurrentBag<string>();
        var reported = new System.Collections.Concurrent.ConcurrentBag<ValidationFailure>();
        var notTried = 0;
        var tried = 0;
        Parallel.ForEach(Carriers(), new ParallelOptions { MaxDegreeOfParallelism = 4 }, carrier =>
        {
            var rules = carrier.Rules.Where(r => r.Guideline == guidelines).ToList();
            if (rules.Count == 0) return;
            List<ValidationFailure> failures;
            try
            {
                var instance = IsoSample.Minimal(carrier.Validated);
                var validator = Activator.CreateInstance(carrier.ValidatorType)!;
                failures = (List<ValidationFailure>)RunMethod.MakeGenericMethod(carrier.Validated).Invoke(null, [validator, instance, iso])!;
            }
            catch (Exception)
            {
                Interlocked.Increment(ref notTried);
                return;
            }
            Interlocked.Increment(ref tried);
            foreach (var rule in rules)
            {
                var found = failures.Where(f => f.ErrorCode == rule.Name && f.ErrorMessage.Contains("broken by the test")).ToList();
                if (found.Count == 0) notReported.Add($"{carrier.ValidatorType.Name}: {rule.Name}");
                foreach (var f in found) reported.Add(f);
            }
        });
        return (notReported.OrderBy(x => x).ToList(), notTried, tried, reported.ToList());
    }

    [Fact]
    public void EveryRuleGivenToTheCaller_IsReported_WhenTheCallerBreaksIt()
    {
        var (notReported, notTried, tried, reported) = Break(IsoValidationContext.Default.WithRuleJudgement(c => [$"{c.Rule} broken by the test"]), guidelines: false);

        Assert.True(tried > 1000, $"only {tried} validators with a delegated rule were tried ({notTried} could not be)");
        Assert.True(notTried * 20 < tried, $"{notTried} of {tried + notTried} validators could not be tried: no minimal sample");
        Assert.True(notReported.Count == 0, $"{notReported.Count} rules were not reported:\n" + string.Join("\n", notReported.Take(25)));
        // a failure has the severity that the context gives its rule: an error, except the few rules whose default is a warning
        Assert.All(reported, f => Assert.Equal(IsoValidationContext.Default.SettingsOf(f.ErrorCode)?.Severity == RuleSeverity.Warning ? FluentValidation.Severity.Warning : FluentValidation.Severity.Error, f.Severity));
    }

    [Fact]
    public void EveryGuideline_IsReportedAsAWarning_WhenTheCallerBreaksIt()
    {
        var (notReported, notTried, tried, reported) = Break(IsoValidationContext.Default.WithGuidelineCheck(c => [new GuidelineViolation($"{c.Rule} broken by the test")]), guidelines: true);

        Assert.True(tried > 500, $"only {tried} validators with a guideline were tried ({notTried} could not be)");
        Assert.True(notTried * 20 < tried, $"{notTried} of {tried + notTried} validators could not be tried: no minimal sample");
        Assert.True(notReported.Count == 0, $"{notReported.Count} guidelines were not reported:\n" + string.Join("\n", notReported.Take(25)));
        Assert.All(reported, f => Assert.Equal(FluentValidation.Severity.Warning, f.Severity));
    }

    [Fact]
    public void AGuidelineTheCallerTurnsOff_IsNotReported_EvenWhenTheCallerBreaksIt()
    {
        var iso = IsoValidationContext.Default.WithGuidelineCheck(c => [new GuidelineViolation($"{c.Rule} broken by the test")]).SetAllSeverity(RuleSeverity.None);

        var (_, _, tried, reported) = Break(iso, guidelines: true);

        Assert.True(tried > 500);
        Assert.Empty(reported);
    }

    [Fact]
    public void AGuidelineTheCallerMakesAnError_IsAnError()
    {
        var iso = IsoValidationContext.Default.WithGuidelineCheck(c => [new GuidelineViolation($"{c.Rule} broken by the test")]).SetAllSeverity(RuleSeverity.Error);

        var (notReported, _, tried, reported) = Break(iso, guidelines: true);

        Assert.True(tried > 500);
        Assert.Empty(notReported);
        Assert.All(reported, f => Assert.Equal(FluentValidation.Severity.Error, f.Severity));
    }
}
