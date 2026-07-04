using FluentValidation.Results;
using PartnerIntegrationBFF.Api.Contracts.Responses;

namespace PartnerIntegrationBFF.Application.Features.PartnerTransactions;

public sealed record PartnerTransactionSubmissionResult(
    PartnerTransactionSubmissionStatus Status,
    bool IsAccepted,
    string? Reason,
    PartnerTransactionAcceptedResponse? Response,
    IReadOnlyCollection<ValidationFailure> ValidationErrors)
{
    public static PartnerTransactionSubmissionResult Accepted(PartnerTransactionAcceptedResponse response)
    {
        return new PartnerTransactionSubmissionResult(
            PartnerTransactionSubmissionStatus.Accepted,
            true,
            null,
            response,
            []);
    }

    public static PartnerTransactionSubmissionResult Rejected(
        PartnerTransactionSubmissionStatus status,
        string reason)
    {
        return new PartnerTransactionSubmissionResult(status, false, reason, null, []);
    }

    public static PartnerTransactionSubmissionResult ValidationFailed(
        IReadOnlyCollection<ValidationFailure> validationErrors)
    {
        return new PartnerTransactionSubmissionResult(
            PartnerTransactionSubmissionStatus.ValidationFailed,
            false,
            null,
            null,
            validationErrors);
    }
}
