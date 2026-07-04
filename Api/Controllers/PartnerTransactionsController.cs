using System.Text;
using Microsoft.AspNetCore.Mvc;
using PartnerIntegrationBFF.Api.Constants;
using PartnerIntegrationBFF.Api.Contracts.Responses;
using PartnerIntegrationBFF.Application.Abstractions;
using PartnerIntegrationBFF.Application.Constants;

namespace PartnerIntegrationBFF.Api.Controllers;

[ApiController]
[Route(ApiRoutes.PartnerTransactions)]
public sealed class PartnerTransactionsController(
    ITransactionMessagePublisher transactionMessagePublisher,
    IWebhookSignatureGenerator webhookSignatureGenerator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Receive(CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(Request.Body, Encoding.UTF8);
        var rawPayload = await reader.ReadToEndAsync(cancellationToken);
        var signature = Request.Headers[WebhookHeaderNames.Signature].FirstOrDefault();
        var correlationId = Guid.NewGuid();
        var acceptedAt = DateTimeOffset.UtcNow;

        await transactionMessagePublisher.PublishWebhookReceivedAsync(
            correlationId,
            rawPayload,
            signature,
            acceptedAt,
            cancellationToken);

        return Accepted(new WebhookAcceptedResponse(correlationId, acceptedAt));
    }

    [HttpPost("signature")]
    [Consumes("application/json", "text/plain")]
    [ProducesResponseType<WebhookSignatureResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateSignature(CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(Request.Body, Encoding.UTF8);
        var rawPayload = await reader.ReadToEndAsync(cancellationToken);
        var signature = webhookSignatureGenerator.Generate(rawPayload);

        return Ok(new WebhookSignatureResponse(
            WebhookHeaderNames.Signature,
            $"{WebhookSignatureConstants.Sha256Prefix}{signature}"));
    }
}
