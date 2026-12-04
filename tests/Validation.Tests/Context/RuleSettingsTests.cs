// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Text.Json;
using System.Text.RegularExpressions;
using BeneficialStrategies.Iso20022.Messages.Samples;
using BeneficialStrategies.Iso20022.seev;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// The state of the validation has one member for each rule, named as the rule is in the specification, and a rule reads all of its state from the member of its own name: the
/// <c>ErrorCode</c> of a failure is the member that controls it. Its severity (error, warning, none) is the one setting every rule has.
/// </summary>
public class RuleSettingsTests
{
    private static string ValidatorsFolder()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "src", "Validation", "Validators"))) dir = dir.Parent;
        return dir is null ? throw new InvalidOperationException("src/Validation/Validators was not found") : Path.Combine(dir.FullName, "src", "Validation", "Validators");
    }

    private static Dictionary<string, string> Catalog() =>
        JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Path.Combine(ValidatorsFolder(), "rule-settings.json")))!;

    private static IEnumerable<string> ValidatorFiles() =>
        Directory.EnumerateFiles(ValidatorsFolder(), "*.cs", SearchOption.AllDirectories).Where(f => !f.Replace('\\', '/').Contains("/Support/"));

    private static readonly Dictionary<string, Type> SettingsOfKind = new()
    {
        ["rule"] = typeof(RuleSettings),
        ["coexistence"] = typeof(CoexistenceRuleSettings),
        ["occurrence"] = typeof(OccurrenceRuleSettings),
        ["misplaced"] = typeof(MisplacedValueRuleSettings),
        ["supplementary"] = typeof(SupplementaryDataRuleSettings),
        ["guideline"] = typeof(GuidelineRuleSettings),
        ["delegated"] = typeof(RuleSettings),
        ["agreement"] = typeof(AgreementRuleSettings),
    };

    [Fact]
    public void EveryRuleThatHasSomethingToControl_HasAMemberNamedAsTheRule_OfTheTypeThatRuleReads()
    {
        var catalog = Catalog();
        Assert.InRange(catalog.Count, 100, 400);   // the rules with a setting (those with something to control, and those given to the caller), not all the rules of the specification
        foreach (var (name, kind) in catalog)
        {
            var member = typeof(IsoValidationContext).GetProperty(name);
            Assert.True(member is not null, $"IsoValidationContext has no member {name}");
            Assert.Equal(SettingsOfKind[kind], member!.PropertyType);
        }
    }

    [Fact]
    public void EveryMember_IsARuleThatAValidatorChecks_UnderThatName()
    {
        var codes = ValidatorFiles()
            .SelectMany(f => Regex.Matches(File.ReadAllText(f), "ctx\\.(?:Report|Judge|Guide)\\((?:x, )?\"(\\w+)\"|WithErrorCode\\(\"(\\w+)\"\\)").Select(m => m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value))
            .ToHashSet();

        Assert.Empty(Catalog().Keys.Where(name => !codes.Contains(name)));
    }

    [Fact]
    public void ARuleWithNothingToControl_HasNoMember()
    {
        Assert.Null(typeof(IsoValidationContext).GetProperty("InstructedAgentRule"));
        Assert.Throws<ArgumentException>(() => IsoValidationContext.Default.Rule("InstructedAgentRule"));
    }

    [Fact]
    public void ARuleReadsOnlyTheMemberOfItsOwnName()
    {
        // every read of the state in a validator (ctx.Iso().X) is of a member that is the name of a rule of that file, and so is the member that its failures name
        var wrong = new List<string>();
        foreach (var file in ValidatorFiles())
        {
            var text = File.ReadAllText(file);
            foreach (Match read in Regex.Matches(text, @"ctx\.Iso\(\)\.(\w+)"))
            {
                var name = read.Groups[1].Value;
                if (!text.Contains($"ctx.Report(\"{name}\"") && !text.Contains($"WithErrorCode(\"{name}\")") && !text.Contains($"WithName(\"{name}\")")) wrong.Add($"{Path.GetFileName(file)}: {name}");
            }
        }

        Assert.Empty(wrong);
    }

    // seev.001-like message of the tests: a brace in the identification, which only the coexistence rule of the character set refuses (and only when the coexistence is on)
    private static ICorporateActionCancellationAdviceV01 Message()
    {
        var sample = IsoSample.Minimal<ICorporateActionCancellationAdviceV01>();
        var document = IsoDataFactory.With(sample.Identification, d => d.Set(x => x.Identification).To("ACME{1}"));
        return IsoDataFactory.With(sample, b => b.Set(x => x.Identification).To(document));
    }

    private static List<FluentValidation.Results.ValidationFailure> Failures(IsoValidationContext state) =>
        new CorporateActionCancellationAdviceV01Validator().ValidateWith(Message(), state).Errors.Where(e => e.ErrorCode == "CoexistenceCharacterSetXRule").ToList();

    [Fact]
    public void ARule_IsTurnedOffByItsSeverity_OrMadeAWarning_ByItsOwnName()
    {
        var on = IsoValidationContext.Default.WithCoexistence(true);

        Assert.Equal(FluentValidation.Severity.Error, Assert.Single(Failures(on)).Severity);
        Assert.Equal(FluentValidation.Severity.Warning, Assert.Single(Failures(on with { CoexistenceCharacterSetXRule = on.CoexistenceCharacterSetXRule with { Severity = RuleSeverity.Warning } })).Severity);
        Assert.Empty(Failures(on with { CoexistenceCharacterSetXRule = on.CoexistenceCharacterSetXRule with { Severity = RuleSeverity.None } }));
    }

    [Fact]
    public void ChangingOneRule_DoesNotChangeAnother()
    {
        var onlyOne = IsoValidationContext.Default with { CoexistenceCharacterSetXRule = new CoexistenceRuleSettings { Iso15022CoexistenceEnabled = true } };

        Assert.True(onlyOne.CoexistenceCharacterSetXRule.Iso15022CoexistenceEnabled);
        Assert.False(onlyOne.CoexistenceIdentificationRule.Iso15022CoexistenceEnabled);
        Assert.Single(Failures(onlyOne));
    }

    [Fact]
    public void WithCoexistence_SetsTheSwitchOfEveryRuleThatHasOne_AndNoOther()
    {
        var on = IsoValidationContext.Default.WithCoexistence(true);

        var coexistence = typeof(IsoValidationContext).GetProperties().Where(p => p.PropertyType == typeof(CoexistenceRuleSettings)).ToList();
        Assert.True(coexistence.Count >= 5);
        Assert.All(coexistence, p => Assert.True(((CoexistenceRuleSettings)p.GetValue(on)!).Iso15022CoexistenceEnabled));
    }

    [Fact]
    public void SetAllSeverity_None_TurnsEveryRuleOff()
    {
        var off = IsoValidationContext.Default.WithCoexistence(true).SetAllSeverity(RuleSeverity.None);

        Assert.Empty(Failures(off));
        Assert.All(new[] { "CoexistenceCharacterSetXRule", "AdditionalDetailsRule", "SecondLevelTax2Rule" }, name => Assert.Equal(RuleSeverity.None, off.Rule(name).Severity));
    }

    [Fact]
    public void ARuleThatChecksAHeuristic_IsAWarningByDefault()
    {
        Assert.Equal(RuleSeverity.Warning, IsoValidationContext.Default.AdditionalDetailsRule.Severity);
        Assert.Equal(RuleSeverity.Error, IsoValidationContext.Default.SecondLevelTax2Rule.Severity);
    }

    [Fact]
    public void TheUpdaterOfAMessage_CanChangeOneRuleByItsName()
    {
        var state = IsoValidationContext.Default.WithMessageUpdater((iso, _) =>
            iso with { CoexistenceCharacterSetXRule = new CoexistenceRuleSettings { Iso15022CoexistenceEnabled = true } });

        Assert.Single(Failures(state));
    }

    [Fact]
    public void ARuleThatDoesNotExist_IsRefusedByName()
    {
        Assert.Throws<ArgumentException>(() => IsoValidationContext.Default.Rule("NoSuchRule"));
        Assert.Equal(RuleSeverity.Error, IsoValidationContext.Default.Rule("CoexistenceCharacterSetXRule").Severity);
    }

    [Fact]
    public void ARuleTurnedOffForOneSenderByTheUpdater_IsNotTurnedOffForAnotherMessageOnAnotherThread()
    {
        // the updater of the message turns the rule off for sender "ACME{1}" only. What it returns is the state of that validation, and of nothing else: the registered state is not
        // touched, and the settings are not kept anywhere that the next validation (this thread or another) reads
        var registered = IsoValidationContext.Default.WithCoexistence(true).WithMessageUpdater((iso, message) =>
            ((ICorporateActionCancellationAdviceV01)message).Identification.Identification.ToString()!.StartsWith("ACME")
                ? iso with { CoexistenceCharacterSetXRule = iso.CoexistenceCharacterSetXRule with { Severity = RuleSeverity.None } }
                : iso);
        var validator = new CorporateActionCancellationAdviceV01Validator();

        ICorporateActionCancellationAdviceV01 From(string sender)
        {
            var sample = IsoSample.Minimal<ICorporateActionCancellationAdviceV01>();
            var document = IsoDataFactory.With(sample.Identification, d => d.Set(x => x.Identification).To(sender + "{1}"));
            return IsoDataFactory.With(sample, b => b.Set(x => x.Identification).To(document));
        }

        bool Refused(string sender) => validator.ValidateWith(From(sender), registered).Errors.Any(e => e.ErrorCode == "CoexistenceCharacterSetXRule");

        var wrong = Enumerable.Range(0, 2000).AsParallel().WithDegreeOfParallelism(8).Count(i => i % 2 == 0 ? Refused("ACME") : !Refused("OTHR"));

        Assert.Equal(0, wrong);
        Assert.Equal(RuleSeverity.Error, registered.CoexistenceCharacterSetXRule.Severity);   // the registered state itself was never changed
        Assert.True(Refused("OTHR"));
    }

    // ── what a sweep sweeps is what implements the interface ────────────────────────────────────────────────────────────────────────────────────────────

    private static IEnumerable<System.Reflection.PropertyInfo> MembersImplementing(Type capability) =>
        typeof(IsoValidationContext).GetProperties().Where(p => capability.IsAssignableFrom(p.PropertyType));

    [Fact]
    public void WithCoexistence_SweepsEveryMemberThatImplementsTheInterface_AndOnlyThose()
    {
        var on = IsoValidationContext.Default.WithCoexistence(true);

        var implementing = MembersImplementing(typeof(ICoexistenceWith15022ChangesRuleBehavior)).ToList();
        Assert.True(implementing.Count >= 5);
        Assert.All(implementing, p => Assert.True(((ICoexistenceWith15022ChangesRuleBehavior)p.GetValue(on)!).Iso15022CoexistenceEnabled, p.Name));
        Assert.Equal(implementing.Count, typeof(IsoValidationContext).GetProperties().Count(p => p.PropertyType.IsAssignableTo(typeof(ICoexistenceWith15022ChangesRuleBehavior)) && ((ICoexistenceWith15022ChangesRuleBehavior)p.GetValue(on)!).Iso15022CoexistenceEnabled));
    }

    [Fact]
    public void WithOccurrenceKey_AndTheMisplacedValueFilter_SweepEveryMemberThatImplementsTheirInterface()
    {
        Func<OccurrenceCandidate, object?> key = _ => "same";
        Func<MisplacedValueCandidate, bool> filter = _ => false;
        var changed = IsoValidationContext.Default.WithOccurrenceKey(key).WithMisplacedValueFilter(filter);

        var occurrence = MembersImplementing(typeof(IOccurrenceKeyChangesRuleBehavior)).ToList();
        var misplaced = MembersImplementing(typeof(IMisplacedValueReportingChangesRuleBehavior)).ToList();
        Assert.True(occurrence.Count >= 20 && misplaced.Count >= 5);
        Assert.All(occurrence, p => Assert.Same(key, ((IOccurrenceKeyChangesRuleBehavior)p.GetValue(changed)!).OccurrenceKey));
        Assert.All(misplaced, p => Assert.Same(filter, ((IMisplacedValueReportingChangesRuleBehavior)p.GetValue(changed)!).ReportMisplacedValue));
    }

    [Fact]
    public void SetAllSeverity_SweepsEveryMember_ThroughTheSeverityInterface()
    {
        var off = IsoValidationContext.Default.SetAllSeverity(RuleSeverity.None);

        var all = MembersImplementing(typeof(ISeverityChangesRuleBehavior)).ToList();
        Assert.Equal(Catalog().Count, all.Count);   // every rule that has settings implements it
        Assert.All(all, p => Assert.Equal(RuleSeverity.None, ((ISeverityChangesRuleBehavior)p.GetValue(off)!).Severity));
    }

    [Fact]
    public void EveryMember_ImplementsTheSeverityInterface()
    {
        Assert.All(typeof(IsoValidationContext).GetProperties().Where(p => typeof(RuleSettings).IsAssignableFrom(p.PropertyType)), p => Assert.True(typeof(ISeverityChangesRuleBehavior).IsAssignableFrom(p.PropertyType)));
    }
}
