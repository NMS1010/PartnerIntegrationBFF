namespace PartnerIntegrationBFF.Application.Features.PartnerTransactions;

public enum PartnerTransactionSubmissionStatus
{
    Accepted,
    InvalidSignature,
    InvalidPayload,
    ValidationFailed,
    PartnerVerificationFailed
}
