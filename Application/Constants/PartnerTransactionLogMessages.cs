namespace PartnerIntegrationBFF.Application.Constants;

public static class PartnerTransactionLogMessages
{
    public const string PartnerVerificationFailed = "Partner verification failed for transaction {TransactionReference} and partner {PartnerId}.";
    public const string PartnerTransactionAccepted = "Partner transaction {TransactionReference} accepted for partner {PartnerId}.";
    public const string WebhookProcessingRejected = "Partner transaction webhook {CorrelationId} rejected with status {Status}. Reason: {Reason}";
    public const string WebhookProcessingFailed = "Partner transaction webhook {CorrelationId} failed. Reason: {Reason}";
}
