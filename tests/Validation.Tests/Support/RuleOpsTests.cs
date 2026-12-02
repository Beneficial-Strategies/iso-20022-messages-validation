// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.
//
// Tests of the helpers that the generated rules read through (Validators/Support/RuleOps.cs, written by generate_validators.py).
// tools/generator/run_oracle.py also runs this file against the prototype's copy of the helpers (namespace Gen).

using Xunit;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

public class RuleOpsTests
{
    private sealed record Institution(string? BICFI = null, string? LEI = null, Member? ClearingSystemMemberIdentification = null);

    private sealed record Member(string? MemberIdentification, string? ClearingSystemIdentification);

    private sealed record Agent(Institution? FinancialInstitutionIdentification);

    private static Agent Bic(string bic) => new(new Institution(BICFI: bic));

    [Fact]
    public void ABranchOfTheSameInstitution_HasTheSameFirstEightCharactersOfTheBic()
    {
        Assert.True(RuleOps.IsBranchOf(Bic("DEUTDEFF500"), Bic("DEUTDEFFXXX")));
    }

    [Fact]
    public void AnotherInstitution_IsNotABranch()
    {
        Assert.False(RuleOps.IsBranchOf(Bic("BNPAFRPPXXX"), Bic("DEUTDEFFXXX")));
    }

    [Fact]
    public void WithNoKindOfIdentifierInCommon_NothingCanBeSaidAgainstIt()
    {
        var byLei = new Agent(new Institution(LEI: "529900T8BM49AURSDO55"));
        Assert.True(RuleOps.IsBranchOf(byLei, Bic("DEUTDEFFXXX")));
        Assert.True(RuleOps.IsBranchOf(new Agent(new Institution()), Bic("DEUTDEFFXXX")));
        Assert.True(RuleOps.IsBranchOf(Bic("DEUTDEFFXXX"), null));
    }

    [Fact]
    public void TheLeiAndTheClearingMemberAreComparedToo()
    {
        Assert.False(RuleOps.IsBranchOf(new Agent(new Institution(LEI: "A")), new Agent(new Institution(LEI: "B"))));
        Assert.True(RuleOps.IsBranchOf(
            new Agent(new Institution(ClearingSystemMemberIdentification: new Member("123", "USABA"))),
            new Agent(new Institution(ClearingSystemMemberIdentification: new Member("123", "USABA")))));
        Assert.False(RuleOps.IsBranchOf(
            new Agent(new Institution(ClearingSystemMemberIdentification: new Member("123", "USABA"))),
            new Agent(new Institution(ClearingSystemMemberIdentification: new Member("456", "USABA")))));
        // the same number in another clearing system is not a common identifier
        Assert.True(RuleOps.IsBranchOf(
            new Agent(new Institution(ClearingSystemMemberIdentification: new Member("123", "USABA"))),
            new Agent(new Institution(ClearingSystemMemberIdentification: new Member("456", "GBDSC")))));
    }

    [Fact]
    public void ValuesThatArePresentAreAllSame_AndAbsentOnesDoNotCount()
    {
        Assert.True(RuleOps.AllSame(new object?[] { "EUR", null, "EUR" }));
        Assert.False(RuleOps.AllSame(new object?[] { "EUR", "USD" }));
        Assert.True(RuleOps.AllSame(new object?[] { }));
    }

    [Fact]
    public void ValuesThatArePresentAreAllDifferent_AndAbsentOnesDoNotCount()
    {
        Assert.True(RuleOps.AllDifferent(new object?[] { "A", null, "B", null }));
        Assert.False(RuleOps.AllDifferent(new object?[] { "A", "B", "A" }));
        Assert.True(RuleOps.AllDifferent(new object?[] { }));
        Assert.True(RuleOps.AllDifferent(new object?[] { "A" }));
    }

    [Fact]
    public void AtMostOne_CountsTheRowsThatHaveAValue_AndSurplusNamesEachAfterTheFirstInTheOrderOfTheItems()
    {
        var rows = new (string Property, object? Value, int Row)[] { ("B[2].Amount", "x", 2), ("B[0].Rate", "x", 0), ("B[1].Amount", null, 1), ("B[3].Amount", "x", 3) };

        Assert.False(RuleOps.AtMostOne(rows));
        Assert.True(RuleOps.AtMostOne(rows.Take(1)));
        Assert.True(RuleOps.AtMostOne(new (string, object?, int)[] { }));
        Assert.Equal(new[] { ("B[2].Amount", "B[0].Rate"), ("B[3].Amount", "B[0].Rate") }, RuleOps.Surplus(rows, IsoValidationContext.Default.SecondLevelTax2Rule.OccurrenceKey, "R", "B"));
    }

    [Fact]
    public void Substring_IsOneBased_AndStopsAtTheEnd()
    {
        Assert.Equal("pacs.003", RuleOps.Substring("pacs.003.001.10", 1, 8));
        Assert.Equal("10", RuleOps.Substring("pacs.003.001.10", 14, 8));
        Assert.Null(RuleOps.Substring("abc", 5, 2));
        Assert.Null(RuleOps.Substring(null, 1, 2));
    }

    [Fact]
    public void Differing_NamesTheRowsWhoseValueIsNotTheFirstOnes_AndTheKeyOfTheStateSaysWhatIsTheSame()
    {
        var rows = new (string Property, object? Value, int Row)[] { ("A[0].Currency", "EUR", 0), ("A[1].Currency", "USD", 1), ("A[2].Currency", null, 2), ("A[3].Currency", "eur", 3) };

        Assert.Equal(new[] { ("A[1].Currency", "A[0].Currency"), ("A[3].Currency", "A[0].Currency") }, RuleOps.Differing(rows, IsoValidationContext.Default.SecondLevelTax2Rule.OccurrenceKey, "R", "A"));   // by default the text decides
        Func<OccurrenceCandidate, object?> ignoringCase = c => c.Kind == OccurrenceKind.Value ? c.Item.ToString()!.ToUpperInvariant() : new object();
        Assert.Equal(new[] { ("A[1].Currency", "A[0].Currency") }, RuleOps.Differing(rows, ignoringCase, "R", "A"));                                                     // the caller's key decides
    }
}
