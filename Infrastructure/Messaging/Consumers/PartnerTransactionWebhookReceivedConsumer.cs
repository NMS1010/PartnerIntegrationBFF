using MassTransit;
using PartnerIntegrationBFF.Application.Abstractions;
using PartnerIntegrationBFF.Application.Constants;
using PartnerIntegrationBFF.BuildingBlocks.Messaging.Contracts;

namespace PartnerIntegrationBFF.Infrastructure.Messaging.Consumers;

public sealed class PartnerTransactionWebhookReceivedConsumer(
    IPartnerTransactionService partnerTransactionService,
    ILogger<PartnerTransactionWebhookReceivedConsumer> logger) : IConsumer<PartnerTransactionWebhookReceived>
{
    public async Task Consume(ConsumeContext<PartnerTransactionWebhookReceived> context)
    {
        try
        {
            var result = await partnerTransactionService.ProcessAsync(
                context.Message,
                context.CancellationToken);

            if (!result.IsAccepted)
            {
                logger.LogWarning(
                    PartnerTransactionLogMessages.WebhookProcessingRejected,
                    context.Message.CorrelationId,
                    result.Status,
                    result.Reason ?? string.Join(", ", result.ValidationErrors));
            }
        }
        catch (Exception e)
        {
            logger.LogError(
                e,
                PartnerTransactionLogMessages.WebhookProcessingFailed,
                context.Message.CorrelationId,
                e.Message);
            throw;
        }
    }
}
