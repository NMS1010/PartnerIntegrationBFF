using PartnerIntegrationBFF.Application.Abstractions;
using PartnerIntegrationBFF.BuildingBlocks.Constants;

namespace PartnerIntegrationBFF.Infrastructure.PartnerVerification;

public sealed class PartnerVerificationClient(IHttpClientFactory httpClientFactory) : IPartnerVerificationClient
{
    public async Task<bool> VerifyAsync(string partnerId, CancellationToken cancellationToken)
    {
        var httpClient = httpClientFactory.CreateClient(PartnerVerificationClientConstants.HttpClientName);

        using var response = await httpClient.GetAsync(
            string.Format(
                PartnerVerificationClientConstants.VerifyPathFormat,
                Uri.EscapeDataString(partnerId)),
            cancellationToken);

        return response.IsSuccessStatusCode;
    }
}
