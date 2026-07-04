using MassTransit;

namespace PartnerIntegrationBFF.BuildingBlocks.Messaging.Contracts;

public sealed record PartnerTransactionSubmitted(Guid CorrelationId) : CorrelatedBy<Guid>
{
    public required string PartnerId { get; init; }

    public required string TransactionReference { get; init; }

    public required decimal Amount { get; init; }

    public required string Currency { get; init; }

    public required DateTimeOffset Timestamp { get; init; }
}
