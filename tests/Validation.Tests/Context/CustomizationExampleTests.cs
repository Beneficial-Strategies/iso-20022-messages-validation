// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Messages.Samples;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;

namespace BeneficialStrategies.Iso20022.Messages.Validation.Examples;

// The code of docs/CustomizingValidation.md, compiled and run, so that the document cannot drift from the package. When one changes, change the other.

/// <summary>What the company knows about a counterparty. A record: it is immutable, as the state of the validation is.</summary>
public sealed record Partner(string Name, DateOnly CertificateExpires, int MaxInstructions, IReadOnlySet<string> AgreedElements);

/// <summary>The company's own directory of counterparties (a database, a cache of one).</summary>
public interface IPartnerDirectory
{
    Partner? Find(string sender);
}

/// <summary>A requirement of the company that is not in the specification: the certificate of the counterparty must be current.</summary>
public sealed class PartnerCertificateIsCurrent : AbstractValidator<ICustomerCreditTransferInitiationV13>
{
    public PartnerCertificateIsCurrent(TimeProvider clock)
    {
        RuleFor(x => x.GroupHeader.MessageIdentification).Custom((_, ctx) =>
        {
            if (ctx.Iso().GetCustomProperty<Partner>("partner") is { } partner && partner.CertificateExpires < DateOnly.FromDateTime(clock.GetUtcNow().Date))
                ctx.AddFailure(new ValidationFailure("GroupHeader.MessageIdentification", $"The certificate of {partner.Name} expired on {partner.CertificateExpires:yyyy-MM-dd}.") { ErrorCode = "PartnerCertificateExpired" });
        });
    }
}

/// <summary>Another: a counterparty sends no more payment instructions in a message than it may.</summary>
public sealed class PartnerSendsNoMoreThanItMay : AbstractValidator<ICustomerCreditTransferInitiationV13>
{
    public PartnerSendsNoMoreThanItMay()
    {
        RuleFor(x => x.PaymentInformation).Custom((instructions, ctx) =>
        {
            var count = instructions.Count();
            if (ctx.Iso().GetCustomProperty<Partner>("partner") is { } partner && count > partner.MaxInstructions)
                ctx.AddFailure(new ValidationFailure("PaymentInformation", $"{partner.Name} may send {partner.MaxInstructions} payment instructions in a message, and sent {count}.") { ErrorCode = "PartnerInstructionLimit" });
        });
    }
}

public class CustomizationExampleTests(Xunit.Abstractions.ITestOutputHelper output)
{
    private sealed class Directory : IPartnerDirectory
    {
        public Partner? Find(string sender) => sender == "ACME"
            ? new Partner("ACME", new DateOnly(2026, 6, 30), MaxInstructions: 0, AgreedElements: new HashSet<string> { "InvestorCapacity" })
            : null;
    }

    private sealed class Clock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    // At startup: what the validators of the company are, and how the state of every validation is made.
    private static ServiceProvider Startup(DateTimeOffset now)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IPartnerDirectory, Directory>();
        services.AddSingleton<TimeProvider>(new Clock(now));
        services.AddSingleton<PartnerCertificateIsCurrent>();
        services.AddSingleton<PartnerSendsNoMoreThanItMay>();

        services.AddIso20022MessageValidators(["pain.001.001.13"]);
        services.ConfigureIsoValidationContext((provider, iso) =>
        {
            var partners = provider.GetRequiredService<IPartnerDirectory>();
            return iso
                .WithCustomValidations(provider.GetRequiredService<PartnerCertificateIsCurrent>(), provider.GetRequiredService<PartnerSendsNoMoreThanItMay>())
                .WithMessageUpdater((state, message) =>
                {
                    // the convention of this company: the identification of a message starts with the code of the sender
                    var sender = ((ICustomerCreditTransferInitiationV13)message).GroupHeader.MessageIdentification.ToString()![..4];
                    return partners.Find(sender) is { } partner
                        ? state.SetCustomProperty("partner", partner).WithAgreement(use => partner.AgreedElements.Contains(use.Element) ? [] : [$"{use.Element} is not agreed with {partner.Name}"])
                        : state;
                });
        });
        return services.BuildServiceProvider();
    }

    private static ICustomerCreditTransferInitiationV13 From(string sender)
    {
        var sample = IsoSample.Minimal<ICustomerCreditTransferInitiationV13>();
        var header = IsoDataFactory.With(sample.GroupHeader, h => h.Set(x => x.MessageIdentification).To(new Max35Text(sender + "-0001")));
        return IsoDataFactory.With(sample, b => b.Set(x => x.GroupHeader).To(header));
    }

    private static IEnumerable<string> Messages(ServiceProvider provider, string sender) =>
        provider.GetRequiredService<IValidator<ICustomerCreditTransferInitiationV13>>().Validate(From(sender)).Errors
            .Where(e => e.ErrorCode is "PartnerCertificateExpired" or "PartnerInstructionLimit").Select(e => e.ErrorMessage);

    [Fact]
    public void ACounterpartyWithAnExpiredCertificate_IsRefused_InTheWordsOfTheCompany()
    {
        using var provider = Startup(new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero));
        var messages = Messages(provider, "ACME").ToList();
        foreach (var m in messages) output.WriteLine(m);

        Assert.Contains("The certificate of ACME expired on 2026-06-30.", messages);
        Assert.Contains(messages, m => m.StartsWith("ACME may send 0 payment instructions"));
    }

    [Fact]
    public void TheSameMessageFromAnotherCounterparty_OrWithACurrentCertificate_IsNot()
    {
        using var provider = Startup(new DateTimeOffset(2026, 6, 1, 0, 0, 0, TimeSpan.Zero));

        Assert.DoesNotContain("The certificate of ACME expired on 2026-06-30.", Messages(provider, "ACME"));
        Assert.Empty(Messages(provider, "OTHR"));   // unknown to the directory: no property, nothing to branch on
    }

    [Fact]
    public void TheAgreementsOfTheCounterparty_AreWhatTheRulesThatNeedAnAgreementAsk()
    {
        using var provider = Startup(DateTimeOffset.UtcNow);
        var iso = provider.GetRequiredService<IsoValidationContext>();

        Assert.Single(iso.CustomValidations.Take(1));
        Assert.Equal(2, iso.CustomValidations.Count());
        Assert.Empty(iso.CustomProperties);   // the registered state holds none: a message gets its own
    }
}
