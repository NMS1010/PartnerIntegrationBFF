namespace PartnerIntegrationBFF.Application.Constants;

public static class WebhookErrorMessages
{
    public const string MissingSignature = "Webhook signature is required.";
    public const string InvalidSignature = "Webhook signature is invalid.";
    public const string InvalidPayload = "Webhook payload could not be parsed.";
}
