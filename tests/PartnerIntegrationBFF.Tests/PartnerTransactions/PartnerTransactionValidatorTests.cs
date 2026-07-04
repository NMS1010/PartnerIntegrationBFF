using PartnerIntegrationBFF.Api.Contracts.Requests;
using PartnerIntegrationBFF.Application.Constants;
using PartnerIntegrationBFF.Application.Features.PartnerTransactions;

namespace PartnerIntegrationBFF.Tests.PartnerTransactions;

public sealed class PartnerTransactionValidatorTests
{
    private readonly PartnerTransactionValidator _validator = new();

    [Fact]
    public void Validate_ReturnsValid_WhenRequestIsValid()
    {
        var request = new PartnerTransactionRequest
        {
            PartnerId = "P-1001",
            TransactionReference = "TXN-99823",
            Amount = 250.00m,
            Currency = "USD",
            Timestamp = DateTimeOffset.Parse("2024-05-10T14:30:00Z")
        };

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_ReturnsErrors_WhenRequiredFieldsAreMissing()
    {
        var request = new PartnerTransactionRequest();

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.PartnerId));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.TransactionReference));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.Amount));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.Currency));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.Timestamp));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_ReturnsAmountError_WhenAmountIsNotPositive(decimal amount)
    {
        var request = CreateValidRequest();
        request = new PartnerTransactionRequest
        {
            PartnerId = request.PartnerId,
            TransactionReference = request.TransactionReference,
            Amount = amount,
            Currency = request.Currency,
            Timestamp = request.Timestamp
        };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(request.Amount));
    }

    [Fact]
    public void Validate_ReturnsCurrencyError_WhenCurrencyIsInvalid()
    {
        var request = CreateValidRequest();
        request = new PartnerTransactionRequest
        {
            PartnerId = request.PartnerId,
            TransactionReference = request.TransactionReference,
            Amount = request.Amount,
            Currency = "NOPE",
            Timestamp = request.Timestamp
        };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(request.Currency)
            && error.ErrorMessage == PartnerTransactionValidationMessages.CurrencyInvalid);
    }

    private static PartnerTransactionRequest CreateValidRequest()
    {
        return new PartnerTransactionRequest
        {
            PartnerId = "P-1001",
            TransactionReference = "TXN-99823",
            Amount = 250.00m,
            Currency = "USD",
            Timestamp = DateTimeOffset.UtcNow
        };
    }
}
