using PartnerIntegrationBFF.BuildingBlocks.Constants;

namespace PartnerIntegrationBFF.BuildingBlocks.PartnerVerification;

public sealed class PartnerVerificationOptions
{
    public string BaseUrl { get; set; } = PartnerVerificationClientConstants.DefaultBaseUrl;

    public int TimeoutSeconds { get; set; } = 3;

    public int MaxRetryAttempts { get; set; } = 3;

    public int RetryDelayMilliseconds { get; set; } = 200;

    public double RetryBackoffMultiplier { get; set; } = 2;
}
