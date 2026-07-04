using MassTransit;
using PartnerIntegrationBFF.Api.Contracts.Requests;
using PartnerIntegrationBFF.Application.Abstractions;
using PartnerIntegrationBFF.BuildingBlocks.Messaging.Contracts;

namespace PartnerIntegrationBFF.Infrastructure.Messaging;

public sealed class MassTransitTransactionPublisher(IPublishEndpoint publishEndpoint) : ITransactionMessagePublisher
{
    public Task PublishWebhookReceivedAsync(
        Guid correlationId,
        string rawPayload,
        string? signature,
        DateTimeOffset receivedAt,
        CancellationToken cancellationToken)
    {
        var message = new PartnerTransactionWebhookReceived(correlationId)
        {
            RawPayload = rawPayload,
            Signature = signature,
            ReceivedAt = receivedAt
        };

        return publishEndpoint.Publish(message, cancellationToken);
    }

    public Task PublishSubmittedAsync(
        Guid correlationId,
        PartnerTransactionRequest request,
        CancellationToken cancellationToken)
    {
        var message = new PartnerTransactionSubmitted(correlationId)
        {
            PartnerId = request.PartnerId!,
            TransactionReference = request.TransactionReference!,
            Amount = request.Amount!.Value,
            Currency = request.Currency!.ToUpperInvariant(),
            Timestamp = request.Timestamp!.Value
        };

        return publishEndpoint.Publish(message, cancellationToken);
    }
}
