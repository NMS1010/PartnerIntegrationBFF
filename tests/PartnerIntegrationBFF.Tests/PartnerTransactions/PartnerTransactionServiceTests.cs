using Microsoft.Extensions.Logging.Abstractions;
using System.Globalization;
using PartnerIntegrationBFF.Api.Contracts.Requests;
using PartnerIntegrationBFF.Application.Abstractions;
using PartnerIntegrationBFF.Application.Features.PartnerTransactions;
using PartnerIntegrationBFF.BuildingBlocks.Messaging.Contracts;

namespace PartnerIntegrationBFF.Tests.PartnerTransactions;

public sealed class PartnerTransactionServiceTests
{
    [Fact]
    public async Task ProcessAsync_DoesNotPublishSubmittedMessage_WhenValidationFails()
    {
        var publisher = new FakeTransactionMessagePublisher();
        var service = CreateService(
            publisher: publisher,
            signatureVerifier: new FakeWebhookSignatureVerifier(true));

        var result = await service.ProcessAsync(
            CreateWebhookReceived(CreatePayload(amount: 0)),
            CancellationToken.None);

        Assert.False(result.IsAccepted);
        Assert.Equal(PartnerTransactionSubmissionStatus.ValidationFailed, result.Status);
        Assert.Equal(0, publisher.SubmittedPublishCount);
    }

    [Fact]
    public async Task ProcessAsync_DoesNotPublishSubmittedMessage_WhenSignatureIsInvalid()
    {
        var publisher = new FakeTransactionMessagePublisher();
        var service = CreateService(
            publisher: publisher,
            signatureVerifier: new FakeWebhookSignatureVerifier(false));

        var result = await service.ProcessAsync(
            CreateWebhookReceived(CreatePayload(), "bad-signature"),
            CancellationToken.None);

        Assert.False(result.IsAccepted);
        Assert.Equal(PartnerTransactionSubmissionStatus.InvalidSignature, result.Status);
        Assert.Equal(0, publisher.SubmittedPublishCount);
    }

    [Fact]
    public async Task ProcessAsync_PublishesSubmittedMessage_WhenPartnerIsVerified()
    {
        var publisher = new FakeTransactionMessagePublisher();
        var service = CreateService(publisher: publisher);

        var message = CreateWebhookReceived(CreatePayload());

        var result = await service.ProcessAsync(
            message,
            CancellationToken.None);

        Assert.True(result.IsAccepted);
        Assert.NotNull(result.Response);
        Assert.Equal(1, publisher.SubmittedPublishCount);
        Assert.Equal(message.CorrelationId, publisher.SubmittedCorrelationId);
    }

    [Fact]
    public async Task ProcessAsync_DoesNotPublishSubmittedMessage_WhenPartnerIsNotVerified()
    {
        var publisher = new FakeTransactionMessagePublisher();
        var service = CreateService(
            verificationClient: new FakePartnerVerificationClient(false),
            publisher: publisher);

        var result = await service.ProcessAsync(
            CreateWebhookReceived(CreatePayload()),
            CancellationToken.None);

        Assert.False(result.IsAccepted);
        Assert.Equal(PartnerTransactionSubmissionStatus.PartnerVerificationFailed, result.Status);
        Assert.Equal(0, publisher.SubmittedPublishCount);
    }

    private static PartnerTransactionService CreateService(
        IPartnerVerificationClient? verificationClient = null,
        FakeTransactionMessagePublisher? publisher = null,
        IWebhookSignatureVerifier? signatureVerifier = null)
    {
        return new PartnerTransactionService(
            new PartnerTransactionValidator(),
            signatureVerifier ?? new FakeWebhookSignatureVerifier(true),
            verificationClient ?? new FakePartnerVerificationClient(true),
            publisher ?? new FakeTransactionMessagePublisher(),
            NullLogger<PartnerTransactionService>.Instance);
    }

    private static string CreatePayload(decimal amount = 250.00m)
    {
        var formattedAmount = amount.ToString(CultureInfo.InvariantCulture);

        return $$"""
        {
          "partnerId": "P-1001",
          "transactionReference": "TXN-99823",
          "amount": {{formattedAmount}},
          "currency": "USD",
          "timestamp": "2024-05-10T14:30:00Z"
        }
        """;
    }

    private static PartnerTransactionWebhookReceived CreateWebhookReceived(
        string rawPayload,
        string? signature = "signature")
    {
        return new PartnerTransactionWebhookReceived(Guid.NewGuid())
        {
            RawPayload = rawPayload,
            Signature = signature,
            ReceivedAt = DateTimeOffset.UtcNow
        };
    }

    private sealed class FakePartnerVerificationClient(bool isVerified) : IPartnerVerificationClient
    {
        public Task<bool> VerifyAsync(string partnerId, CancellationToken cancellationToken)
        {
            return Task.FromResult(isVerified);
        }
    }

    private sealed class FakeWebhookSignatureVerifier(bool isVerified) : IWebhookSignatureVerifier
    {
        public bool Verify(string payload, string? signature)
        {
            return isVerified;
        }
    }

    private sealed class FakeTransactionMessagePublisher : ITransactionMessagePublisher
    {
        public int SubmittedPublishCount { get; private set; }

        public Guid SubmittedCorrelationId { get; private set; }

        public Task PublishWebhookReceivedAsync(
            Guid correlationId,
            string rawPayload,
            string? signature,
            DateTimeOffset receivedAt,
            CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public Task PublishSubmittedAsync(
            Guid correlationId,
            PartnerTransactionRequest request,
            CancellationToken cancellationToken)
        {
            SubmittedCorrelationId = correlationId;
            SubmittedPublishCount++;
            return Task.CompletedTask;
        }
    }
}
