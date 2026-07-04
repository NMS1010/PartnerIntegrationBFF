using FluentValidation;
using PartnerIntegrationBFF.Api.Middleware;
using PartnerIntegrationBFF.Application.Abstractions;
using PartnerIntegrationBFF.Application.Constants;
using PartnerIntegrationBFF.Application.Features.PartnerTransactions;
using PartnerIntegrationBFF.Application.Webhooks;
using PartnerIntegrationBFF.BuildingBlocks.PartnerVerification;
using PartnerIntegrationBFF.BuildingBlocks.Registration;
using PartnerIntegrationBFF.Infrastructure.Messaging;
using PartnerIntegrationBFF.Infrastructure.Messaging.Consumers;
using PartnerIntegrationBFF.Infrastructure.PartnerVerification;
using PartnerIntegrationBFF.Infrastructure.Webhooks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddBuildingBlocks(
    builder.Configuration,
    typeof(PartnerTransactionWebhookReceivedConsumer).Assembly);
builder.Services.Configure<WebhookSignatureOptions>(
    builder.Configuration.GetSection(WebhookSignatureConstants.SectionName));
builder.Services.AddValidatorsFromAssemblyContaining<PartnerTransactionValidator>();
builder.Services.AddScoped<IWebhookSignatureVerifier, HmacWebhookSignatureVerifier>();
builder.Services.AddScoped<IWebhookSignatureGenerator, HmacWebhookSignatureVerifier>();
builder.Services.AddScoped<IPartnerTransactionService, PartnerTransactionService>();
builder.Services.AddScoped<ITransactionMessagePublisher, MassTransitTransactionPublisher>();
builder.Services.AddPartnerVerificationHttpClient<IPartnerVerificationClient, PartnerVerificationClient>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseExceptionHandler();

app.UseAuthorization();

app.MapControllers();

app.Run();
