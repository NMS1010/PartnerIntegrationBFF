using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Reflection;
using PartnerIntegrationBFF.BuildingBlocks.Constants;
using PartnerIntegrationBFF.BuildingBlocks.Messaging;
using PartnerIntegrationBFF.BuildingBlocks.PartnerVerification;

namespace PartnerIntegrationBFF.BuildingBlocks.Registration;

public static class BuildingBlocksRegistration
{
    public static IServiceCollection AddBuildingBlocks(
        this IServiceCollection services,
        IConfiguration configuration,
        params Assembly[] consumerAssemblies)
    {
        services.Configure<PartnerVerificationOptions>(
            configuration.GetSection(PartnerVerificationClientConstants.SectionName));
        services.Configure<MessagingOptions>(
            configuration.GetSection(MessagingConstants.SectionName));

        services.AddMassTransit(configurator =>
        {
            configurator.SetKebabCaseEndpointNameFormatter();
            configurator.AddConsumers(consumerAssemblies);

            configurator.UsingRabbitMq((context, cfg) =>
            {
                var options = context.GetRequiredService<IOptions<MessagingOptions>>().Value;

                cfg.Host(options.Host, options.Port, options.VirtualHost, host =>
                {
                    host.Username(options.Username);
                    host.Password(options.Password);
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}
