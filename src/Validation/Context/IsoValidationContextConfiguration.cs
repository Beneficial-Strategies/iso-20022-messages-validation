// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

namespace BeneficialStrategies.Iso20022.Messages.Validation;

/// <summary>One change of the state that every validation starts from, registered by <c>ConfigureIsoValidationContext</c>.</summary>
internal sealed record IsoValidationContextConfiguration(Func<IServiceProvider, IsoValidationContext, IsoValidationContext> Apply);
