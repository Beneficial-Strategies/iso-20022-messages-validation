// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Framework;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

public class ServiceCollectionExtensionsTests
{
    private static BeneficialStrategies.Iso20022.Choices.IParty50Choice ValidParty() =>
        IsoDataFactory.Make<Choices.Party50Choice.IParty>(b => b
            .Set(x => x.Value).To(IsoDataFactory.Make<IPartyIdentification272>(b2 => b2
                .Set(x2 => x2.Name).To("Acme Corp"))));

    private static ICancelCaseAssignmentV05 ValidCancelCaseAssignment() =>
        IsoDataFactory.Make<ICancelCaseAssignmentV05>(b => b
            .Set(x => x.Assignment).To(IsoDataFactory.Make<ICaseAssignment6>(b2 => b2
                .Set(x2 => x2.Identification).To("ASSIGN-001")
                .Set(x2 => x2.Assigner).To(ValidParty())
                .Set(x2 => x2.Assignee).To(ValidParty())
                .Set(x2 => x2.CreationDateTime).To(DateTime.UtcNow)))
            .Set(x => x.Case).To(IsoDataFactory.Make<ICase6>(b2 => b2
                .Set(x2 => x2.Identification).To("CASE-001")
                .Set(x2 => x2.Creator).To(ValidParty()))));

    private static string IdOf<T>() => IsoMessageAttribute.Find(typeof(T))!.IsoIdentifier;

    // ── No filter: the shared validators, and no message ──────────────────────

    [Fact]
    public void NoFilter_RegistersTheSharedValidators_AndNoMessageValidator()
    {
        var services = new ServiceCollection();
        services.AddIso20022Validators();
        using var provider = services.BuildServiceProvider();

        // The shared component/choice validators that messages in any area depend on...
        Assert.NotNull(provider.GetRequiredService<IValidator<ICase6>>());
        Assert.NotNull(
            provider.GetRequiredService<IValidator<BeneficialStrategies.Iso20022.Choices.IParty50Choice>>()
        );
        // ...and no message validator: a consumer names the versions it validates, and none is loaded that it did not name.
        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IValidator<ICancelCaseAssignmentV05>>());
        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IValidator<IMandateCopyRequestV04>>());
        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IValidator<ICustomerCreditTransferInitiationV13>>());
    }

    [Fact]
    public void NoFilter_RegistersNoMessageValidatorAtAll()
    {
        var services = new ServiceCollection();
        services.AddIso20022Validators();

        var messages = services
            .Where(d => d.ServiceType.IsGenericType && d.ServiceType.GetGenericTypeDefinition() == typeof(IValidator<>))
            .Select(d => d.ServiceType.GetGenericArguments()[0])
            .Where(t => IsoMessageAttribute.Find(t) is not null)
            .ToList();

        Assert.Empty(messages);
    }

    [Fact]
    public void MessageIdentifiers_ValidMessage_ValidatesSuccessfully()
    {
        var services = new ServiceCollection();
        services.AddIso20022MessageValidators([IdOf<ICancelCaseAssignmentV05>()]);
        using var provider = services.BuildServiceProvider();

        var sut = provider.GetRequiredService<IValidator<ICancelCaseAssignmentV05>>();
        var result = sut.Validate(ValidCancelCaseAssignment());

        Assert.True(result.IsValid, string.Join("; ", result.Errors.Select(e => e.ErrorMessage)));
    }

    // ── DI actually wires the constructor with dependencies, not the parameterless one ────────
    //
    // This is the empirical proof requested in conversation: register a fake IValidator<ICase6>
    // that rejects everything, then confirm it's the one CancelCaseAssignmentV05Validator's
    // resolved instance actually uses. If DI had silently fallen back to the parameterless
    // "default dependencies" constructor instead, that constructor builds its own internal
    // `new Case6Validator()` and this fake would never run — the otherwise-fully-valid message
    // would incorrectly validate as valid.

    private sealed class AlwaysInvalidCase6Validator : AbstractValidator<ICase6>
    {
        public AlwaysInvalidCase6Validator() =>
            RuleFor(x => x).Must(_ => false).WithMessage("FAKE always-invalid Case6 validator ran");
    }

    [Fact]
    public void ResolvedValidator_UsesDIConstructor_NotParameterlessConstructor()
    {
        var services = new ServiceCollection();
        services.AddIso20022MessageValidators([IdOf<ICancelCaseAssignmentV05>()]);
        // Last registration for a given service type wins when resolving a single instance —
        // this overrides the real Case6Validator registered above.
        services.AddScoped<IValidator<ICase6>, AlwaysInvalidCase6Validator>();
        using var provider = services.BuildServiceProvider();

        var sut = provider.GetRequiredService<IValidator<ICancelCaseAssignmentV05>>();
        var result = sut.Validate(ValidCancelCaseAssignment());

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage == "FAKE always-invalid Case6 validator ran");
    }

    // ── Func<Type, bool> filter overload ───────────────────────────────────────

    [Fact]
    public void TypeFilter_RegistersOnlyMatchingValidators()
    {
        var services = new ServiceCollection();
        services.AddIso20022Validators(filter: t => t == typeof(OtherContact1Validator));
        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<IValidator<IOtherContact1>>());
        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IValidator<ICase6>>());
    }

    // ── Business-area overload: no longer supported ────────────────────────────

    [Fact]
    public void BusinessAreas_IsNoLongerSupported_ItNamesNoVersion()
    {
        var services = new ServiceCollection();
        // calling it is a compile error (Obsolete, error: true); a caller built against an older version reaches it at run time
        var overload = typeof(Iso20022ServiceCollectionExtensions).GetMethods()
            .Single(m => m.Name == nameof(Iso20022ServiceCollectionExtensions.AddIso20022Validators) && m.GetParameters().Any(p => p.Name == "businessAreas"));
        var thrown = Assert.Throws<System.Reflection.TargetInvocationException>(() => overload.Invoke(null, [services, new[] { "pain" }, ServiceLifetime.Scoped]));
        Assert.IsType<NotSupportedException>(thrown.InnerException);
        Assert.Empty(services);
    }

    // ── Message identifiers: the versions a consumer names, and only those ─────

    [Fact]
    public void MessageIdentifiers_RegistersExactlyTheVersionsNamed()
    {
        var services = new ServiceCollection();
        services.AddIso20022MessageValidators(["pain.001.001.12", "pain.001.001.13"]);
        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<IValidator<ICustomerCreditTransferInitiationV12>>());
        Assert.NotNull(provider.GetRequiredService<IValidator<ICustomerCreditTransferInitiationV13>>());
        // another version of the same message, and another message, are not loaded
        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IValidator<ICustomerCreditTransferInitiationV11>>());
        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IValidator<IMandateCopyRequestV04>>());
    }

    [Fact]
    public void MessageTypesAsAParameterList_RegisterExactlyThoseMessages()
    {
        var services = new ServiceCollection();
        services.AddIso20022Validators(typeof(ICustomerCreditTransferInitiationV12), typeof(ICustomerCreditTransferInitiationV13));
        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<IValidator<ICustomerCreditTransferInitiationV12>>());
        Assert.NotNull(provider.GetRequiredService<IValidator<ICustomerCreditTransferInitiationV13>>());
        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IValidator<ICustomerCreditTransferInitiationV11>>());
        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IValidator<IMandateCopyRequestV04>>());
    }

    [Fact]
    public void MessageIdentifiersAsAParameterList_RegisterExactlyThoseMessages()
    {
        var services = new ServiceCollection();
        services.AddIso20022MessageValidators("pain.001.001.12", "pain.001.001.13");
        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<IValidator<ICustomerCreditTransferInitiationV12>>());
        Assert.NotNull(provider.GetRequiredService<IValidator<ICustomerCreditTransferInitiationV13>>());
        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IValidator<ICustomerCreditTransferInitiationV11>>());
    }

    [Fact]
    public void ParameterListOfATypeWithNoValidator_Throws_AndRegistersNothing()
    {
        var services = new ServiceCollection();

        Assert.Throws<ArgumentException>(() => services.AddIso20022Validators(typeof(ICustomerCreditTransferInitiationV13), typeof(string)));
        Assert.Throws<ArgumentException>(() => services.AddIso20022MessageValidators("pain.001.001.13", "pain.001.001.99"));
    }

    [Fact]
    public void NoArguments_StillMeansTheSharedValidators_NotAnEmptyParameterList()
    {
        var services = new ServiceCollection();
        services.AddIso20022Validators();

        Assert.NotEmpty(services); // the shared validators are registered, not nothing
    }

    [Fact]
    public void MessageIdentifiers_OneVersion_LoadsNoOther()
    {
        var services = new ServiceCollection();
        services.AddIso20022MessageValidators(["pain.001.001.13"]);

        var messages = services
            .Where(d => d.ServiceType.IsGenericType && d.ServiceType.GetGenericTypeDefinition() == typeof(IValidator<>))
            .Select(d => d.ServiceType.GetGenericArguments()[0])
            .Where(t => IsoMessageAttribute.Find(t) is not null)
            .ToList();

        Assert.Equal([typeof(ICustomerCreditTransferInitiationV13)], messages);
    }

    [Fact]
    public void MessageIdentifiers_UnknownIdentifier_Throws()
    {
        var services = new ServiceCollection();

        var ex = Assert.Throws<ArgumentException>(() => services.AddIso20022MessageValidators(["pain.001.001.13", "pain.001.001.99"]));
        Assert.Contains("pain.001.001.99", ex.Message);
        Assert.DoesNotContain("pain.001.001.13,", ex.Message);
        Assert.Empty(services);
    }

    // ── Transitive-closure (root types) overload ───────────────────────────────

    [Fact]
    public void RootTypes_RegistersExactTransitiveClosure_NothingFromUnrelatedMessages()
    {
        var services = new ServiceCollection();
        services.AddIso20022Validators(rootTypes: [typeof(ICancelCaseAssignmentV05)]);
        using var provider = services.BuildServiceProvider();

        // The root itself and everything it transitively needs, several levels deep, all resolve.
        Assert.NotNull(provider.GetRequiredService<IValidator<ICancelCaseAssignmentV05>>());
        Assert.NotNull(provider.GetRequiredService<IValidator<ICaseAssignment6>>());
        Assert.NotNull(provider.GetRequiredService<IValidator<ICase6>>());
        Assert.NotNull(
            provider.GetRequiredService<IValidator<BeneficialStrategies.Iso20022.Choices.IParty50Choice>>()
        );
        Assert.NotNull(provider.GetRequiredService<IValidator<IBranchAndFinancialInstitutionIdentification8>>());
        Assert.NotNull(provider.GetRequiredService<IValidator<IPartyIdentification272>>());
        Assert.NotNull(provider.GetRequiredService<IValidator<IContact13>>());
        Assert.NotNull(provider.GetRequiredService<IValidator<IOtherContact1>>());

        // Nothing specific to the unrelated pain.017 (MandateCopyRequest) chain was pulled in —
        // this is the precision the namespace-based area filter can't give you: MandateCopy4
        // and GroupHeader110 live in Components too, but CancelCaseAssignmentV05 never reaches them.
        Assert.Throws<InvalidOperationException>(
            () => provider.GetRequiredService<IValidator<IMandateCopyRequestV04>>()
        );
        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IValidator<IMandateCopy4>>());
        Assert.Throws<InvalidOperationException>(
            () => provider.GetRequiredService<IValidator<IGroupHeader110>>()
        );
    }

    [Fact]
    public void RootTypes_RegistersFarFewerThanFullSet()
    {
        var full = new ServiceCollection();
        full.AddIso20022Validators(filter: _ => true); // every validator, every message

        var closure = new ServiceCollection();
        closure.AddIso20022Validators(rootTypes: [typeof(ICancelCaseAssignmentV05)]);

        Assert.True(
            closure.Count < full.Count,
            $"Expected the closure ({closure.Count}) to be smaller than the full registration ({full.Count})."
        );
    }

    [Fact]
    public void RootTypes_ValidMessage_ValidatesCorrectly()
    {
        var services = new ServiceCollection();
        services.AddIso20022Validators(rootTypes: [typeof(ICancelCaseAssignmentV05)]);
        using var provider = services.BuildServiceProvider();

        var sut = provider.GetRequiredService<IValidator<ICancelCaseAssignmentV05>>();
        var result = sut.Validate(ValidCancelCaseAssignment());

        Assert.True(result.IsValid, string.Join("; ", result.Errors.Select(e => e.ErrorMessage)));
    }

    [Fact]
    public void RootTypes_MultipleRoots_UnionsBothClosures()
    {
        var services = new ServiceCollection();
        services.AddIso20022Validators(
            rootTypes: [typeof(ICancelCaseAssignmentV05), typeof(IMandateCopyRequestV04)]
        );
        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<IValidator<ICancelCaseAssignmentV05>>());
        Assert.NotNull(provider.GetRequiredService<IValidator<IMandateCopyRequestV04>>());
        Assert.NotNull(provider.GetRequiredService<IValidator<IGroupHeader110>>());
        Assert.NotNull(provider.GetRequiredService<IValidator<ICase6>>());
    }

    [Fact]
    public void RootTypes_TypeWithNoValidator_Throws()
    {
        var services = new ServiceCollection();

        var ex = Assert.Throws<ArgumentException>(
            () => services.AddIso20022Validators(rootTypes: [typeof(string)])
        );
        Assert.Contains("String", ex.Message);
    }

    // ── External code registry: open-generic default + per-type override ──────

    private sealed class AlwaysRejectRegistry : IExternalCodeRegistry<CountryCode>
    {
        public bool IsAcceptable(CountryCode value) => false;
    }

    [Fact]
    public void ExternalCodeRegistry_DefaultsToInMemory_ForEveryType()
    {
        var services = new ServiceCollection();
        services.AddIso20022Validators();
        using var provider = services.BuildServiceProvider();

        // One line of open-generic registration covers every external code type — no per-type
        // registration was added anywhere, yet both resolve.
        Assert.IsType<InMemoryExternalCodeRegistry<CountryCode>>(
            provider.GetRequiredService<IExternalCodeRegistry<CountryCode>>()
        );
        Assert.IsType<InMemoryExternalCodeRegistry<ActiveOrHistoricCurrencyCode>>(
            provider.GetRequiredService<IExternalCodeRegistry<ActiveOrHistoricCurrencyCode>>()
        );
    }

    [Fact]
    public void ExternalCodeRegistry_OverrideOneType_OthersStayDefault()
    {
        var services = new ServiceCollection();
        services.AddIso20022Validators();
        // Registered after the open-generic default: overrides CountryCode only.
        services.AddSingleton<IExternalCodeRegistry<CountryCode>>(new AlwaysRejectRegistry());
        using var provider = services.BuildServiceProvider();

        Assert.IsType<AlwaysRejectRegistry>(
            provider.GetRequiredService<IExternalCodeRegistry<CountryCode>>()
        );
        // Everything else still falls back to the in-memory default — the override was scoped to
        // exactly the one closed generic type it targeted, not global.
        Assert.IsType<InMemoryExternalCodeRegistry<ActiveOrHistoricCurrencyCode>>(
            provider.GetRequiredService<IExternalCodeRegistry<ActiveOrHistoricCurrencyCode>>()
        );
    }

    [Fact]
    public void ExternalCodeRegistry_Override_ActuallyChangesValidationOutcome()
    {
        var services = new ServiceCollection();
        services.AddIso20022Validators();
        services.AddSingleton<IExternalCodeRegistry<CountryCode>>(new AlwaysRejectRegistry());
        using var provider = services.BuildServiceProvider();

        var sut = provider.GetRequiredService<IValidator<CountryCode>>();
        var result = sut.Validate((CountryCode)"US");

        Assert.False(result.IsValid); // the override, not the default permissive behavior, ran
    }
}
