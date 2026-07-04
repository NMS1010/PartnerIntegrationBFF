using System.Text.Json;
using FluentValidation;
using PartnerIntegrationBFF.Api.Contracts.Requests;
using PartnerIntegrationBFF.Api.Contracts.Responses;
using PartnerIntegrationBFF.Application.Abstractions;
using PartnerIntegrationBFF.Application.Constants;
using PartnerIntegrationBFF.BuildingBlocks.Messaging.Contracts;

namespace PartnerIntegrationBFF.Application.Features.PartnerTransactions;

public sealed class PartnerTransactionService(
    IValidator<PartnerTransactionRequest> validator,
    IWebhookSignatureVerifier webhookSignatureVerifier,
    IPartnerVerificationClient partnerVerificationClient,
    ITransactionMessagePublisher transactionMessagePublisher,
    ILogger<PartnerTransactionService> logger) : IPartnerTransactionService
{
    public async Task<PartnerTransactionSubmissionResult> ProcessAsync(
        PartnerTransactionWebhookReceived message,
        CancellationToken cancellationToken)
    {
        if (!webhookSignatureVerifier.Verify(message.RawPayload, message.Signature))
        {
            var reason = string.IsNullOrWhiteSpace(message.Signature)
                ? WebhookErrorMessages.MissingSignature
                : WebhookErrorMessages.InvalidSignature;

            return PartnerTransactionSubmissionResult.Rejected(
                PartnerTransactionSubmissionStatus.InvalidSignature,
                reason);
        }

        var request = Deserialize(message.RawPayload);
        if (request is null)
        {
            return PartnerTransactionSubmissionResult.Rejected(
                PartnerTransactionSubmissionStatus.InvalidPayload,
                WebhookErrorMessages.InvalidPayload);
        }

        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return PartnerTransactionSubmissionResult.ValidationFailed(validationResult.Errors);
        }

        var isVerified = await partnerVerificationClient.VerifyAsync(request.PartnerId!, cancellationToken);
        if (!isVerified)
        {
            logger.LogWarning(
                PartnerTransactionLogMessages.PartnerVerificationFailed,
                request.TransactionReference,
                request.PartnerId);

            return PartnerTransactionSubmissionResult.Rejected(
                PartnerTransactionSubmissionStatus.PartnerVerificationFailed,
                PartnerTransactionErrorMessages.PartnerVerificationFailed);
        }

        await transactionMessagePublisher.PublishSubmittedAsync(message.CorrelationId, request, cancellationToken);

        var response = new PartnerTransactionAcceptedResponse(
            request.TransactionReference!,
            PartnerTransactionStatuses.Accepted,
            DateTimeOffset.UtcNow);

        logger.LogInformation(
            PartnerTransactionLogMessages.PartnerTransactionAccepted,
            request.TransactionReference,
            request.PartnerId);

        return PartnerTransactionSubmissionResult.Accepted(response);
    }

    private static PartnerTransactionRequest? Deserialize(string rawPayload)
    {
        try
        {
            return JsonSerializer.Deserialize<PartnerTransactionRequest>(
                rawPayload,
                new JsonSerializerOptions(JsonSerializerDefaults.Web));
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
