namespace PartnerIntegrationBFF.Api.Contracts.Responses;

public sealed record PartnerTransactionAcceptedResponse(
    string TransactionReference,
    string Status,
    DateTimeOffset AcceptedAt);
