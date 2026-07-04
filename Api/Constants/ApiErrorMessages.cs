namespace PartnerIntegrationBFF.Api.Constants;

public static class ApiErrorMessages
{
    public const string RequestBodyKey = "request";
    public const string RequestBodyRequired = "Request body is required.";
    public const string ValidationFailedTitle = "Validation failed";
    public const string PartnerVerificationFailedTitle = "Partner verification failed";
    public const string InvalidSignatureTitle = "Invalid webhook signature";
    public const string InvalidPayloadTitle = "Invalid webhook payload";
    public const string PartnerVerificationTimeout = "Partner verification API timed out.";
    public const string UnhandledException = "Unhandled exception.";
    public const string ServiceUnavailableTitle = "Service unavailable";
    public const string UnexpectedServerErrorTitle = "Unexpected server error";
    public const string RequestCouldNotBeCompleted = "The request could not be completed.";
}
