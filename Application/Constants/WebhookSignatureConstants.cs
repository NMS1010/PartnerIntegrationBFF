namespace PartnerIntegrationBFF.Application.Constants;

public static class WebhookSignatureConstants
{
    public const string SectionName = "WebhookSignature";
    public const string DefaultSecret = "local-development-secret";
    public const string Sha256Prefix = "sha256=";
}
