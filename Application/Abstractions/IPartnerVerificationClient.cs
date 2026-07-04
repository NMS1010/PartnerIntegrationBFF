namespace PartnerIntegrationBFF.Application.Abstractions;

public interface IPartnerVerificationClient
{
    Task<bool> VerifyAsync(string partnerId, CancellationToken cancellationToken);
}
