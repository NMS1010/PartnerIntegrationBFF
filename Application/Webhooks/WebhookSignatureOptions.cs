using PartnerIntegrationBFF.Application.Constants;

namespace PartnerIntegrationBFF.Application.Webhooks;

public sealed class WebhookSignatureOptions
{
    public string Secret { get; set; } = WebhookSignatureConstants.DefaultSecret;
}
