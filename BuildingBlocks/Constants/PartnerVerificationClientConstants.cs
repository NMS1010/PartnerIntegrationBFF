namespace PartnerIntegrationBFF.BuildingBlocks.Constants;

public static class PartnerVerificationClientConstants
{
    public const string SectionName = "PartnerVerification";
    public const string HttpClientName = "partner-verification";
    public const string DefaultBaseUrl = "http://localhost:5000";
    public const string VerifyPathFormat = "api/v1/partner-verification/partners/{0}/verify";
}
