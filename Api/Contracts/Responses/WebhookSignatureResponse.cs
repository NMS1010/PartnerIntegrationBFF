namespace PartnerIntegrationBFF.Api.Contracts.Responses;

public sealed record WebhookSignatureResponse(
    string HeaderName,
    string Signature);
