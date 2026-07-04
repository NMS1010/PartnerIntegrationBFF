using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PartnerIntegrationBFF.BuildingBlocks.Constants;
using PartnerIntegrationBFF.BuildingBlocks.PartnerVerification;
using Polly;
using Polly.Extensions.Http;

namespace PartnerIntegrationBFF.BuildingBlocks.PartnerVerification;

public static class PartnerVerificationHttpClientBuilderExtensions
{
    public static IServiceCollection AddPartnerVerificationHttpClient<TClient, TImplementation>(
        this IServiceCollection services,
        Action<IHttpClientBuilder>? configureBuilder = null)
        where TClient : class
        where TImplementation : class, TClient
    {
        var builder = services
            .AddHttpClient(PartnerVerificationClientConstants.HttpClientName, (serviceProvider, client) =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<PartnerVerificationOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            })
            .AddPartnerVerificationRetryPolicy();

        configureBuilder?.Invoke(builder);

        services.AddScoped<TClient, TImplementation>();

        return services;
    }

    private static IHttpClientBuilder AddPartnerVerificationRetryPolicy(this IHttpClientBuilder builder)
    {
        return builder.AddPolicyHandler((serviceProvider, _) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<PartnerVerificationOptions>>().Value;

            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .WaitAndRetryAsync(
                    options.MaxRetryAttempts,
                    retryAttempt => TimeSpan.FromMilliseconds(
                        options.RetryDelayMilliseconds
                        * Math.Pow(options.RetryBackoffMultiplier, retryAttempt - 1)));
        });
    }
}
