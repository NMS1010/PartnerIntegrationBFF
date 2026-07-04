namespace PartnerIntegrationBFF.Application.Abstractions;

public interface IWebhookSignatureVerifier
{
    bool Verify(string payload, string? signature);
}
