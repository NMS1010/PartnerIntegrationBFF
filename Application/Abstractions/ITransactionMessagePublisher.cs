using PartnerIntegrationBFF.Api.Contracts.Requests;

namespace PartnerIntegrationBFF.Application.Abstractions;

public interface ITransactionMessagePublisher
{
    Task PublishWebhookReceivedAsync(
        Guid correlationId,
        string rawPayload,
        string? signature,
        DateTimeOffset receivedAt,
        CancellationToken cancellationToken);

    Task PublishSubmittedAsync(
        Guid correlationId,
        PartnerTransactionRequest request,
        CancellationToken cancellationToken);
}
