using MassTransit;

namespace PartnerIntegrationBFF.BuildingBlocks.Messaging.Contracts;

public sealed record PartnerTransactionWebhookReceived(Guid CorrelationId) : CorrelatedBy<Guid>
{
    public required string RawPayload { get; init; }

    public string? Signature { get; init; }

    public required DateTimeOffset ReceivedAt { get; init; }
}
