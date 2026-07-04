using PartnerIntegrationBFF.BuildingBlocks.Constants;

namespace PartnerIntegrationBFF.BuildingBlocks.Messaging;

public sealed class MessagingOptions
{
    public string Host { get; set; } = MessagingConstants.DefaultHost;
    public ushort Port { get; set; } = MessagingConstants.DefaultPort;

    public string VirtualHost { get; set; } = MessagingConstants.DefaultVirtualHost;

    public string Username { get; set; } = MessagingConstants.DefaultUsername;

    public string Password { get; set; } = MessagingConstants.DefaultPassword;
}
