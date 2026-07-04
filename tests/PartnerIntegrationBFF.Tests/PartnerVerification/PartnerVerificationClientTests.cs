using System.Net;
using Microsoft.Extensions.DependencyInjection;
using PartnerIntegrationBFF.Application.Abstractions;
using PartnerIntegrationBFF.BuildingBlocks.PartnerVerification;
using PartnerIntegrationBFF.Infrastructure.PartnerVerification;

namespace PartnerIntegrationBFF.Tests.PartnerVerification;

public sealed class PartnerVerificationClientTests
{
    [Fact]
    public async Task VerifyAsync_UsesPollyRetryPolicy_AndReturnsTrue()
    {
        var handler = new SequenceHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable),
            new HttpResponseMessage(HttpStatusCode.OK));

        var client = CreateClient(handler, maxRetryAttempts: 3);

        var result = await client.VerifyAsync("P-1001", CancellationToken.None);

        Assert.True(result);
        Assert.Equal(2, handler.CallCount);
    }

    [Fact]
    public async Task VerifyAsync_ReturnsFalse_WhenPollyRetriesAreExhausted()
    {
        var handler = new SequenceHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable),
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable),
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));

        var client = CreateClient(handler, maxRetryAttempts: 2);

        var result = await client.VerifyAsync("P-1001", CancellationToken.None);

        Assert.False(result);
        Assert.Equal(3, handler.CallCount);
    }

    private static IPartnerVerificationClient CreateClient(
        HttpMessageHandler handler,
        int maxRetryAttempts)
    {
        var services = new ServiceCollection();

        services.Configure<PartnerVerificationOptions>(options =>
        {
            options.BaseUrl = "http://localhost";
            options.TimeoutSeconds = 3;
            options.MaxRetryAttempts = maxRetryAttempts;
            options.RetryDelayMilliseconds = 1;
            options.RetryBackoffMultiplier = 2;
        });

        services.AddPartnerVerificationHttpClient<IPartnerVerificationClient, PartnerVerificationClient>(
            builder => builder.ConfigurePrimaryHttpMessageHandler(() => handler));

        return services.BuildServiceProvider().GetRequiredService<IPartnerVerificationClient>();
    }

    private sealed class SequenceHttpMessageHandler : HttpMessageHandler
    {
        private readonly Queue<HttpResponseMessage> _responses;

        public SequenceHttpMessageHandler(params HttpResponseMessage[] responses)
        {
            _responses = new Queue<HttpResponseMessage>(responses);
        }

        public int CallCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            CallCount++;
            return Task.FromResult(_responses.Dequeue());
        }
    }

}
