using FluentValidation;
using System.Globalization;
using PartnerIntegrationBFF.Api.Contracts.Requests;
using PartnerIntegrationBFF.Application.Constants;

namespace PartnerIntegrationBFF.Application.Features.PartnerTransactions;

public sealed class PartnerTransactionValidator : AbstractValidator<PartnerTransactionRequest>
{
    private static readonly Lazy<HashSet<string>> ValidCurrencies = new(CreateValidCurrencies);

    public PartnerTransactionValidator()
    {
        RuleFor(request => request.PartnerId)
            .NotEmpty()
            .WithMessage(PartnerTransactionValidationMessages.PartnerIdRequired);

        RuleFor(request => request.TransactionReference)
            .NotEmpty()
            .WithMessage(PartnerTransactionValidationMessages.TransactionReferenceRequired);

        RuleFor(request => request.Amount)
            .NotNull()
            .WithMessage(PartnerTransactionValidationMessages.AmountRequired)
            .GreaterThan(0)
            .WithMessage(PartnerTransactionValidationMessages.AmountGreaterThanZero);

        RuleFor(request => request.Currency)
            .NotEmpty()
            .WithMessage(PartnerTransactionValidationMessages.CurrencyRequired)
            .Must(currency => currency is not null && ValidCurrencies.Value.Contains(currency.ToUpperInvariant()))
            .WithMessage(PartnerTransactionValidationMessages.CurrencyInvalid);

        RuleFor(request => request.Timestamp)
            .NotNull()
            .WithMessage(PartnerTransactionValidationMessages.TimestampRequired);
    }

    private static HashSet<string> CreateValidCurrencies()
    {
        return CultureInfo.GetCultures(CultureTypes.SpecificCultures)
            .Select(culture => new RegionInfo(culture.Name).ISOCurrencySymbol)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }
}
