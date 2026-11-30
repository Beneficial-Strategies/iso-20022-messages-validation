// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

global using BeneficialStrategies.Iso20022;
global using BeneficialStrategies.Iso20022.Amounts;
global using BeneficialStrategies.Iso20022.SimpleTypes;
global using BeneficialStrategies.Iso20022.camt;
global using BeneficialStrategies.Iso20022.head;
global using BeneficialStrategies.Iso20022.pacs;
global using BeneficialStrategies.Iso20022.pain;
global using BeneficialStrategies.Iso20022.Choices;
global using BeneficialStrategies.Iso20022.Codesets;
global using BeneficialStrategies.Iso20022.Components;
global using BeneficialStrategies.Iso20022.ExternalSchema;
global using BeneficialStrategies.Iso20022.Serialization;
global using BeneficialStrategies.Iso20022.Messages.Validation;
global using BeneficialStrategies.Iso20022.Messages.Validation.camt;
global using BeneficialStrategies.Iso20022.Messages.Validation.head;
global using BeneficialStrategies.Iso20022.Messages.Validation.pacs;
global using BeneficialStrategies.Iso20022.Messages.Validation.pain;
global using BeneficialStrategies.Iso20022.Messages.Validation.ChoiceValidators;
global using BeneficialStrategies.Iso20022.Messages.Validation.CodesetValidators;
global using BeneficialStrategies.Iso20022.Messages.Validation.Components;
global using FluentValidation;
global using FluentValidation.TestHelper;
global using Microsoft.Extensions.DependencyInjection;
global using Xunit;
global using BeneficialStrategies.Iso20022.Factory;
