namespace PartnerIntegrationBFF.Application.Abstractions;

public interface IWebhookSignatureGenerator
{
    string Generate(string payload);
}
