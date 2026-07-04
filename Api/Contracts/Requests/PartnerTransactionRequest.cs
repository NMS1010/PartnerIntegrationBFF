namespace PartnerIntegrationBFF.Api.Contracts.Requests;

public sealed class PartnerTransactionRequest
{
    public string? PartnerId { get; init; }

    public string? TransactionReference { get; init; }

    public decimal? Amount { get; init; }

    public string? Currency { get; init; }

    public DateTimeOffset? Timestamp { get; init; }
}
