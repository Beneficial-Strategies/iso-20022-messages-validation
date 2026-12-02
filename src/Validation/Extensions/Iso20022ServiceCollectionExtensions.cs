// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>
/// Marker type used only to anchor assembly discovery for <see cref="Iso20022ServiceCollectionExtensions"/>
/// — deliberately not any specific validator class, so assembly resolution keeps working even if
/// individual validators are renamed, moved, or removed.
/// </summary>
internal sealed class AssemblyMarker { }

/// <summary>
/// Registers every ISO 20022 FluentValidation validator in this assembly with an
/// <see cref="IServiceCollection"/> in one call.
/// </summary>
/// <remarks>
/// Every validator in this package is registered as <c>IValidator&lt;T&gt;</c> — the same
/// interface FluentValidation's own <c>AddValidatorsFromAssemblyContaining&lt;T&gt;()</c>
/// registers against — which is what lets .NET's built-in DI container select each validator's
/// dependency-injection constructor (the one taking <c>IValidator&lt;T&gt;</c> parameters for its
/// children) over its parameterless "default dependencies" convenience constructor: the container
/// picks the constructor with the most parameters among those where every parameter type is
/// itself resolvable, and once every child validator is registered as <c>IValidator&lt;T&gt;</c>,
/// that's always the DI constructor. See the FluentValidation project's own <c>CLAUDE.md</c> for
/// the constructor-selection background this design relies on.
/// </remarks>
public static class Iso20022ServiceCollectionExtensions
{
    /// <summary>
    /// Registers every ISO 20022 component, choice and code set validator in this assembly as <c>IValidator&lt;T&gt;</c>, and <b>no message
    /// validator</b>: a consumer decides which versions of which messages it validates, and a version that a later snapshot adds is never
    /// loaded unless it is asked for. Name the messages with <see cref="AddIso20022MessageValidators(IServiceCollection, IEnumerable{string}, ServiceLifetime)"/> or the <c>rootTypes</c> overload.
    /// With a <paramref name="filter"/>, the filter alone decides (it is an explicit request).
    /// </summary>
    /// <param name="services">The service collection to register validators with.</param>
    /// <param name="lifetime">
    /// The DI lifetime to register validators with. Defaults to <see cref="ServiceLifetime.Scoped"/>,
    /// matching FluentValidation's own default. Validators are stateless, so
    /// <see cref="ServiceLifetime.Singleton"/> is also safe and can reduce allocations in
    /// high-throughput scenarios if that matters for your workload.
    /// </param>
    /// <param name="filter">
    /// Optional predicate over each concrete validator type (e.g. <c>typeof(Case6Validator)</c>) —
    /// return <see langword="true"/> to register that validator, <see langword="false"/> to skip
    /// it. Pass <see langword="null"/> (the default) to register every validator that is not a message validator.
    /// </param>
    /// <returns><paramref name="services"/>, for chaining.</returns>
    /// <remarks>
    /// If you filter out a validator that another registered validator depends on (e.g. filtering
    /// out <c>Case6Validator</c> while keeping <c>CaseAssignment6Validator</c>, which needs
    /// <c>IValidator&lt;Party50Choice_&gt;</c> but not <c>IValidator&lt;Case6&gt;</c>, is fine —
    /// but filtering out a validator that IS a direct dependency of one you keep is not), DI
    /// resolution of the dependent validator throws at first use, not at registration time — this
    /// is a deliberate fail-fast tradeoff, the same one <c>AddValidatorsFromAssemblyContaining</c>
    /// itself makes. Prefer the business-area overload below when you only want to narrow by ISO
    /// 20022 business area (camt, pain, ...): it automatically keeps every shared component/choice
    /// validator regardless of area, so this failure mode can't happen from area filtering alone.
    /// </remarks>
    public static IServiceCollection AddIso20022Validators(
        this IServiceCollection services,
        ServiceLifetime lifetime = ServiceLifetime.Scoped,
        Func<Type, bool>? filter = null
    )
    {
        services.AddExternalCodeRegistryDefault();

        services.AddValidatorsFromAssemblyContaining<AssemblyMarker>(
            lifetime,
            filter is null
                ? scanResult => !IsMessageValidator(scanResult.InterfaceType.GetGenericArguments()[0])
                : scanResult => filter(scanResult.ValidatorType)
        );

        return services;
    }

    /// <summary>
    /// No longer supported: a business area names no version, and registering every message of an area would load a version that a later
    /// snapshot adds. Name the messages: <see cref="AddIso20022MessageValidators(IServiceCollection, IEnumerable{string}, ServiceLifetime)"/> (<c>"pain.001.001.13"</c>) or the <c>rootTypes</c> overload.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="businessAreas">Ignored.</param>
    /// <param name="lifetime">Ignored.</param>
    /// <returns>Never returns.</returns>
    /// <exception cref="NotSupportedException">Always.</exception>
    [Obsolete("A business area names no version. Name the messages: AddIso20022MessageValidators([\"pain.001.001.13\"]) or AddIso20022Validators(rootTypes: [typeof(ICustomerCreditTransferInitiationV13)]).", error: true)]
    public static IServiceCollection AddIso20022Validators(
        this IServiceCollection services,
        IEnumerable<string> businessAreas,
        ServiceLifetime lifetime = ServiceLifetime.Scoped
    ) =>
        throw new NotSupportedException(
            "A business area names no version of a message. Use AddIso20022MessageValidators with the message identifiers (for example \"pain.001.001.13\"), or the rootTypes overload."
        );

    /// <summary>
    /// Registers the validators of exactly the messages named by their ISO 20022 identifiers (<c>"pain.001.001.12"</c>, <c>"pain.001.001.13"</c>),
    /// each with everything it needs, and nothing else. A newer version of a message is never loaded unless it is named here.
    /// </summary>
    /// <param name="services">The service collection to register validators with.</param>
    /// <param name="messageIdentifiers">The identifiers of the messages, as written in the specification (<c>area.number.001.version</c>).</param>
    /// <param name="lifetime">The DI lifetime to register validators with. Defaults to <see cref="ServiceLifetime.Scoped"/>.</param>
    /// <returns><paramref name="services"/>, for chaining.</returns>
    /// <exception cref="ArgumentException">An identifier names no message that has a validator in this assembly.</exception>
    public static IServiceCollection AddIso20022MessageValidators(
        this IServiceCollection services,
        IEnumerable<string> messageIdentifiers,
        ServiceLifetime lifetime = ServiceLifetime.Scoped
    )
    {
        var byIdentifier = AssemblyScanner
            .FindValidatorsInAssemblyContaining<AssemblyMarker>()
            .Select(result => result.InterfaceType.GetGenericArguments()[0])
            .Select(type => (Type: type, Message: IsoMessageAttribute.Find(type)))
            .Where(x => x.Message is not null)
            .GroupBy(x => x.Message!.IsoIdentifier, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First().Type, StringComparer.Ordinal);

        var identifiers = messageIdentifiers.ToList();
        var unknown = identifiers.Where(id => !byIdentifier.ContainsKey(id)).ToList();
        if (unknown.Count > 0)
        {
            throw new ArgumentException(
                $"No validator for the message(s) {string.Join(", ", unknown)} in this assembly.",
                nameof(messageIdentifiers)
            );
        }

        return services.AddIso20022Validators(identifiers.Select(id => byIdentifier[id]).ToList(), lifetime);
    }

    /// <summary>A message validator is the validator of a type that is a message (it carries the identifier of a message definition).</summary>
    private static bool IsMessageValidator(Type validatedType) => IsoMessageAttribute.Find(validatedType) is not null;

    /// <summary>
    /// Registers ISO 20022 validators for exactly the transitive dependency closure of the given
    /// model types — computed once, via reflection over each validator's own constructors, rather
    /// than approximated by namespace like the business-area overload above.
    /// </summary>
    /// <param name="services">The service collection to register validators with.</param>
    /// <param name="rootTypes">
    /// The ISO 20022 <em>model</em> types you need validated — not validator types — typically one
    /// or more top-level message types, e.g. <c>typeof(CancelCaseAssignmentV05)</c>. Every
    /// component/choice type reachable from these roots through the validators' own
    /// dependency-injection constructors is included automatically; you don't need to enumerate
    /// what's underneath them yourself.
    /// </param>
    /// <param name="lifetime">
    /// The DI lifetime to register validators with. Defaults to <see cref="ServiceLifetime.Scoped"/>.
    /// </param>
    /// <returns><paramref name="services"/>, for chaining.</returns>
    /// <exception cref="ArgumentException">
    /// A type in <paramref name="rootTypes"/> has no validator in this assembly.
    /// </exception>
    /// <remarks>
    /// The dependency graph is built by finding, per validator, the constructor with the most
    /// parameters among constructors where every parameter is <c>IValidator&lt;T&gt;</c> — the
    /// same "most resolvable parameters wins" rule .NET's own container uses to pick the DI
    /// constructor (see this class's own remarks) — and reading off each such T. This assumes the
    /// two-constructor convention this project's own <c>CLAUDE.md</c> establishes for every
    /// validator (a DI constructor whose parameters are exclusively <c>IValidator&lt;T&gt;</c>,
    /// plus a parameterless convenience constructor); it is not a general-purpose DI-parameter
    /// resolver for arbitrary constructor shapes.
    ///
    /// A type in the closure that has no validator at all (e.g. a deliberately out-of-scope
    /// nested type — see the "Coverage Scoping Policy" section of this project's <c>CLAUDE.md</c>)
    /// is simply not registered and does not stop the walk; it's a dead end in the graph, exactly
    /// like it's a dead end in the validators' own <c>SetValidator</c> wiring.
    /// </remarks>
    public static IServiceCollection AddIso20022Validators(
        this IServiceCollection services,
        IEnumerable<Type> rootTypes,
        ServiceLifetime lifetime = ServiceLifetime.Scoped
    )
    {
        services.AddExternalCodeRegistryDefault();

        var byValidatedType = AssemblyScanner
            .FindValidatorsInAssemblyContaining<AssemblyMarker>()
            .ToDictionary(
                result => result.InterfaceType.GetGenericArguments()[0],
                result => (ValidatorType: result.ValidatorType, InterfaceType: result.InterfaceType)
            );

        var roots = rootTypes.Select(ToMessageInterface).ToList();
        foreach (var root in roots)
        {
            if (!byValidatedType.ContainsKey(root))
            {
                throw new ArgumentException(
                    $"No validator found for '{root.FullName}' in this assembly.",
                    nameof(rootTypes)
                );
            }
        }

        var reachable = new HashSet<Type>();
        var queue = new Queue<Type>(roots);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (!reachable.Add(current) || !byValidatedType.TryGetValue(current, out var entry))
            {
                continue;
            }

            foreach (var dependency in GetInjectedValidatedTypes(entry.ValidatorType))
            {
                if (byValidatedType.ContainsKey(dependency) && !reachable.Contains(dependency))
                {
                    queue.Enqueue(dependency);
                }
            }
        }

        // The state of the validation (see IsoValidationContext): the default, changed by ConfigureIsoValidationContext, unless the application registers its own.
        services.TryAddIsoValidationContext();

        var rootSet = new HashSet<Type>(roots);
        foreach (var validatedType in reachable)
        {
            var (validatorType, interfaceType) = byValidatedType[validatedType];
            if (rootSet.Contains(validatedType))
            {
                // The validator a caller asks for starts every validation from the registered state; the validators below it are as they were.
                services.Add(new ServiceDescriptor(validatorType, validatorType, lifetime));
                services.Add(new ServiceDescriptor(
                    interfaceType,
                    provider => IsoSeedingValidator.Wrap(
                        validatedType,
                        (IValidator)provider.GetRequiredService(validatorType),
                        provider.GetRequiredService<IsoValidationContext>()),
                    lifetime));
            }
            else
            {
                services.Add(new ServiceDescriptor(interfaceType, validatorType, lifetime));
            }
        }

        return services;
    }

    /// <summary>
    /// Registers the validators of exactly the messages given, each with everything it needs, and nothing else:
    /// <c>AddIso20022Validators(typeof(ICustomerPaymentStatusReportV11), typeof(ICustomerPaymentStatusReportV12))</c>.
    /// The same as the <c>rootTypes</c> overload, with the messages as a parameter list.
    /// </summary>
    /// <param name="services">The service collection to register validators with.</param>
    /// <param name="messageTypes">The message types (interfaces, or the records that implement them) to validate.</param>
    /// <returns><paramref name="services"/>, for chaining.</returns>
    /// <exception cref="ArgumentException">A type has no validator in this assembly.</exception>
    public static IServiceCollection AddIso20022Validators(this IServiceCollection services, params Type[] messageTypes) =>
        services.AddIso20022Validators(rootTypes: messageTypes, ServiceLifetime.Scoped);

    /// <summary>
    /// Registers the validators of exactly the messages named by their ISO 20022 identifiers, as a parameter list:
    /// <c>AddIso20022MessageValidators("pain.002.001.11", "pain.002.001.12")</c>. The same as the overload that takes a collection.
    /// </summary>
    /// <param name="services">The service collection to register validators with.</param>
    /// <param name="messageIdentifiers">The identifiers of the messages, as written in the specification (<c>area.number.001.version</c>).</param>
    /// <returns><paramref name="services"/>, for chaining.</returns>
    /// <exception cref="ArgumentException">An identifier names no message that has a validator in this assembly.</exception>
    public static IServiceCollection AddIso20022MessageValidators(this IServiceCollection services, params string[] messageIdentifiers) =>
        services.AddIso20022MessageValidators(messageIdentifiers, ServiceLifetime.Scoped);

    /// <summary>A message record is accepted for a root as well as its interface; the validators are those of the interface.</summary>
    /// <summary>
    /// Changes the state that every validation starts from (see <see cref="IsoValidationContext"/>), for the whole application: for example
    /// <c>services.ConfigureIsoValidationContext(iso =&gt; iso.WithCoexistence(true))</c>. It can be called any number of times,
    /// before or after the validators are registered; the changes are applied in the order of the calls, starting from <see cref="IsoValidationContext.Default"/>.
    /// A caller can still supply another state for one call (<see cref="IsoValidationContextExtensions.UseIsoContext{T}"/>), and a container
    /// that needs other values below it sets them for its own validation.
    /// </summary>
    /// <remarks>
    /// An <see cref="IsoValidationContext"/> that the application registers itself (for a state of its own derived from the record) replaces this
    /// configuration: the container hands out the last one registered.
    /// </remarks>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Makes the changed copy of the state it is given (<c>iso with { ... }</c>).</param>
    /// <returns><paramref name="services"/>, for chaining.</returns>
    public static IServiceCollection ConfigureIsoValidationContext(
        this IServiceCollection services,
        Func<IsoValidationContext, IsoValidationContext> configure
    )
    {
        if (configure is null) throw new ArgumentNullException(nameof(configure));
        return services.ConfigureIsoValidationContext((_, iso) => configure(iso));
    }

    /// <summary>
    /// As <see cref="ConfigureIsoValidationContext(IServiceCollection, Func{IsoValidationContext, IsoValidationContext})"/>, for a configuration that needs services of the container: the custom
    /// validations of the application (<see cref="ICustomValidationsChangesRuleBehavior"/>) and its updater of the message usually do (a directory of counterparties, a clock).
    /// <c>services.ConfigureIsoValidationContext((provider, iso) =&gt; iso.WithCustomValidations(provider.GetRequiredService&lt;XyzIdentifierIsCurrent&gt;()))</c>.
    /// The state is made once, when the container is first asked for it (a singleton), so what it captures lives as long as the container: capture singletons.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Makes the changed copy of the state from the container and the state it is given.</param>
    /// <returns><paramref name="services"/>, for chaining.</returns>
    public static IServiceCollection ConfigureIsoValidationContext(
        this IServiceCollection services,
        Func<IServiceProvider, IsoValidationContext, IsoValidationContext> configure
    )
    {
        services.AddSingleton(new IsoValidationContextConfiguration(configure ?? throw new ArgumentNullException(nameof(configure))));
        services.TryAddIsoValidationContext();
        return services;
    }

    private static void TryAddIsoValidationContext(this IServiceCollection services) =>
        services.TryAddSingleton(provider => provider
            .GetServices<IsoValidationContextConfiguration>()
            .Aggregate(IsoValidationContext.Default, (iso, configuration) => configuration.Apply(provider, iso)));

    private static Type ToMessageInterface(Type type) =>
        type.IsInterface
            ? type
            : type.GetInterfaces().FirstOrDefault(i => i.Name == "I" + type.Name && typeof(IOuterRecord).IsAssignableFrom(i)) ?? type;

    /// <summary>
    /// Returns the validated model types (<c>T</c> in <c>IValidator&lt;T&gt;</c>) that
    /// <paramref name="validatorType"/>'s own DI constructor depends on — see the remarks on
    /// the <c>AddIso20022Validators(IEnumerable&lt;Type&gt;, ServiceLifetime)</c> overload above
    /// for exactly what "DI constructor" means here.
    /// </summary>
    private static IEnumerable<Type> GetInjectedValidatedTypes(Type validatorType)
    {
        var diConstructorParameters = validatorType
            .GetConstructors()
            .Select(ctor => ctor.GetParameters())
            .Where(parameters => parameters.Length > 0 && parameters.All(IsValidatorParameter))
            .OrderByDescending(parameters => parameters.Length)
            .FirstOrDefault();

        return diConstructorParameters?.Select(p => p.ParameterType.GetGenericArguments()[0])
            ?? [];

        static bool IsValidatorParameter(ParameterInfo parameter) =>
            parameter.ParameterType.IsGenericType
            && parameter.ParameterType.GetGenericTypeDefinition() == typeof(IValidator<>);
    }

    /// <summary>
    /// Checks every external code set against its live list, read from a host that serves ISO's external code sets
    /// (by default <c>https://iso-20022-external-codesets.beneficialstrategies.com</c>), instead of the values the library was built with.
    /// Call it after <c>AddIso20022Validators</c>; a registry you registered for one code set still wins for that one.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="baseAddress">The host; the public one when <see langword="null"/>. A company can run its own copy.</param>
    /// <param name="configure">Changes the refresh interval, the first-read timeout, or what happens while the host cannot be read.</param>
    /// <param name="client">The HTTP client to read with; a new one (with a five-second timeout) when <see langword="null"/>.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddIso20022LiveExternalCodes(
        this IServiceCollection services,
        Uri? baseAddress = null,
        Action<LiveExternalCodeOptions>? configure = null,
        HttpClient? client = null
    )
    {
        var options = new LiveExternalCodeOptions();
        configure?.Invoke(options);
        services.AddSingleton(options);
        services.AddSingleton<IExternalCodeSource>(_ =>
            new HttpExternalCodeSource(client ?? new HttpClient { Timeout = TimeSpan.FromSeconds(5) }, baseAddress)
        );
        services.AddSingleton(typeof(IExternalCodeRegistry<>), typeof(LiveExternalCodeRegistry<>));
        return services;
    }

    /// <summary>
    /// Registers the open-generic default <see cref="IExternalCodeRegistry{TCode}"/> — one
    /// registration line covers every external code set type, present or future, via .NET's
    /// open-generic DI resolution. <see cref="ServiceCollectionDescriptorExtensions.TryAdd(IServiceCollection,ServiceDescriptor)"/>
    /// so calling <c>AddIso20022Validators</c> more than once, or a caller who registered their
    /// own open-generic default first, doesn't double-register. A caller overriding one specific
    /// code set (e.g. with a database-backed registry) registers
    /// <c>IExternalCodeRegistry&lt;TheirSpecificCode&gt;</c> afterward — the closed-generic
    /// registration wins for that one type via ordinary last-registration-wins resolution; every
    /// other type still falls back to this default.
    /// </summary>
    private static void AddExternalCodeRegistryDefault(this IServiceCollection services) =>
        services.TryAddSingleton(
            typeof(IExternalCodeRegistry<>),
            typeof(InMemoryExternalCodeRegistry<>)
        );
}
