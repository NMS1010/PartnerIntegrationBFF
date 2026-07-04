using Microsoft.Extensions.Options;
using PartnerIntegrationBFF.Application.Constants;
using PartnerIntegrationBFF.Application.Webhooks;
using PartnerIntegrationBFF.Infrastructure.Webhooks;

namespace PartnerIntegrationBFF.Tests.PartnerTransactions;

public sealed class HmacWebhookSignatureVerifierTests
{
    [Fact]
    public void Generate_ReturnsExpectedHmacSha256Signature()
    {
        var verifier = CreateVerifier("test-secret");

        var signature = verifier.Generate("""{"partnerId":"P-1001","amount":250.00}""");

        Assert.Equal("6bee6049c2a9c2c32c32210d0f059755b7a7f2bdb00a347b11096d6e81211987", signature);
    }

    [Fact]
    public void Verify_ReturnsTrue_WhenSignatureHasSha256Prefix()
    {
        var verifier = CreateVerifier("test-secret");
        var payload = """{"partnerId":"P-1001","amount":250.00}""";
        var signature = $"{WebhookSignatureConstants.Sha256Prefix}{verifier.Generate(payload)}";

        var isVerified = verifier.Verify(payload, signature);

        Assert.True(isVerified);
    }

    [Theory]
    [InlineData("\"sha256={0}\"")]
    [InlineData("sha256=sha256={0}")]
    public void Verify_ReturnsTrue_WhenSignatureContainsCopyPasteFormatting(string signatureFormat)
    {
        var verifier = CreateVerifier("test-secret");
        var payload = """{"partnerId":"P-1001","amount":250.00}""";
        var signature = string.Format(signatureFormat, verifier.Generate(payload));

        var isVerified = verifier.Verify(payload, signature);

        Assert.True(isVerified);
    }

    private static HmacWebhookSignatureVerifier CreateVerifier(string secret)
    {
        return new HmacWebhookSignatureVerifier(Options.Create(new WebhookSignatureOptions
        {
            Secret = secret
        }));
    }
}
