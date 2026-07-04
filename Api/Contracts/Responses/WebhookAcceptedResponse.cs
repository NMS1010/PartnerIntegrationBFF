namespace PartnerIntegrationBFF.Api.Contracts.Responses;

public sealed record WebhookAcceptedResponse(
    Guid CorrelationId,
    DateTimeOffset AcceptedAt);
