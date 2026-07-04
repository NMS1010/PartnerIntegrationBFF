using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using PartnerIntegrationBFF.Application.Abstractions;
using PartnerIntegrationBFF.Application.Constants;
using PartnerIntegrationBFF.Application.Webhooks;

namespace PartnerIntegrationBFF.Infrastructure.Webhooks;

public sealed class HmacWebhookSignatureVerifier(IOptions<WebhookSignatureOptions> options) :
    IWebhookSignatureVerifier,
    IWebhookSignatureGenerator
{
    public string Generate(string payload)
    {
        var secretBytes = Encoding.UTF8.GetBytes(options.Value.Secret);
        var payloadBytes = Encoding.UTF8.GetBytes(payload);
        var hash = HMACSHA256.HashData(secretBytes, payloadBytes);

        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public bool Verify(string payload, string? signature)
    {
        if (string.IsNullOrWhiteSpace(signature))
        {
            return false;
        }
        
        var normalizedSignature = NormalizeSignature(signature);
        
        var expectedSignature = Generate(payload);
        
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expectedSignature),
            Encoding.UTF8.GetBytes(normalizedSignature.ToLowerInvariant()));
    }

    private static string NormalizeSignature(string signature)
    {
        var normalizedSignature = signature.Trim().Trim('"');

        while (normalizedSignature.StartsWith(
            WebhookSignatureConstants.Sha256Prefix,
            StringComparison.OrdinalIgnoreCase))
        {
            normalizedSignature = normalizedSignature[WebhookSignatureConstants.Sha256Prefix.Length..];
        }

        return normalizedSignature;
    }
}
