using PartnerIntegrationBFF.Application.Features.PartnerTransactions;
using PartnerIntegrationBFF.BuildingBlocks.Messaging.Contracts;

namespace PartnerIntegrationBFF.Application.Abstractions;

public interface IPartnerTransactionService
{
    Task<PartnerTransactionSubmissionResult> ProcessAsync(
        PartnerTransactionWebhookReceived message,
        CancellationToken cancellationToken);
}
