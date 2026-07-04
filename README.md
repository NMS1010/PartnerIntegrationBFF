# Partner Integration BFF

Backend-for-Frontend service for receiving partner transaction webhooks, validating and verifying them, then publishing accepted transactions to RabbitMQ for downstream processing.

## Overview

This project is a .NET 8 ASP.NET Core Web API built around a partner transaction ingestion flow:

1. A partner submits a transaction payload to `POST /api/v1/partner/transactions`.
2. The API captures the raw request body and the `X-Partner-Signature` header.
3. The raw webhook is published to RabbitMQ as a received event.
4. A MassTransit consumer verifies the HMAC-SHA256 signature.
5. The payload is deserialized and validated with FluentValidation.
6. The partner ID is checked through the mock Partner Verification API with retry resilience.
7. Accepted transactions are published to RabbitMQ as submitted transaction messages.

The service also includes a helper endpoint to generate a signature for local testing:

```text
POST /api/v1/partner/transactions/signature
```

## Tech Stack

- .NET 8 / ASP.NET Core Web API
- FluentValidation
- MassTransit
- RabbitMQ
- Polly retry policies for partner verification calls
- xUnit tests
- Docker Compose for API + RabbitMQ

## Project Structure

```text
Api/                  Controllers, request/response contracts, API constants
Application/          Business logic, validation, abstractions, app constants
Infrastructure/       Messaging, webhook signatures, external client implementations
BuildingBlocks/       Shared registration, messaging, and HTTP client setup
tests/                xUnit test project
```

## Configuration

Local development defaults are in `appsettings.Development.json`.

Key settings:

```json
{
  "WebhookSignature": {
    "Secret": "local-development-secret"
  },
  "Messaging": {
    "Host": "localhost",
    "Port": 5673,
    "VirtualHost": "/",
    "Username": "guest",
    "Password": "guest"
  },
  "PartnerVerification": {
    "BaseUrl": "http://localhost:5084"
  }
}
```

## Run Locally

Start RabbitMQ first. The local appsettings use RabbitMQ on port `5673`.

```bash
docker compose up rabbitmq
```

Run the API:

```bash
dotnet run
```

The API listens on:

```text
http://localhost:5084
```

Swagger is available in Development:

```text
http://localhost:5084/swagger
```

## Run With Docker Compose

Run the API and RabbitMQ together:

```bash
docker compose up --build
```

Services:

- API: `http://localhost:5084`
- RabbitMQ AMQP: `localhost:5672`
- RabbitMQ Management UI: `http://localhost:15672`
- RabbitMQ credentials: `guest` / `guest`

## API Guide

### Generate Transaction Signature

Use this endpoint to generate the `X-Partner-Signature` header value for a payload.

```http
POST /api/v1/partner/transactions/signature
Content-Type: application/json
```

Example:

```bash
curl.exe -X POST "http://localhost:5084/api/v1/partner/transactions/signature" ^
  -H "Content-Type: application/json" ^
  --data-raw "{\"partnerId\":\"P-1001\",\"transactionReference\":\"TXN-99823\",\"amount\":250.00,\"currency\":\"USD\",\"timestamp\":\"2024-05-10T14:30:00Z\"}"
```

Response:

```json
{
  "headerName": "X-Partner-Signature",
  "signature": "sha256=<hmac-sha256-signature>"
}
```

Important: the signature is calculated from the exact raw request body. Use the exact same JSON text when submitting the transaction. Whitespace, newlines, property order, and numeric formatting change the signature.

### Submit Partner Transaction

```http
POST /api/v1/partner/transactions
Content-Type: application/json
X-Partner-Signature: sha256=<hmac-sha256-signature>
```

Example:

```bash
curl.exe -X POST "http://localhost:5084/api/v1/partner/transactions" ^
  -H "Content-Type: application/json" ^
  -H "X-Partner-Signature: sha256=<paste-signature-here>" ^
  --data-raw "{\"partnerId\":\"P-1001\",\"transactionReference\":\"TXN-99823\",\"amount\":250.00,\"currency\":\"USD\",\"timestamp\":\"2024-05-10T14:30:00Z\"}"
```

Accepted response:

```json
{
  "correlationId": "75b54ee7-0a2c-4fcf-ac8c-e47e1a991589",
  "acceptedAt": "2026-07-04T16:30:00Z"
}
```

The initial HTTP response means the webhook was accepted for asynchronous processing. The consumer later validates the signature, payload, partner verification status, and publishes an accepted transaction message if all checks pass.

### Verify Partner

Mock endpoint used by the transaction flow:

```http
GET /api/v1/partner-verification/partners/{partnerId}/verify
```

Example:

```bash
curl.exe "http://localhost:5084/api/v1/partner-verification/partners/P-1001/verify"
```

This endpoint randomly throws a timeout 30% of the time and returns a verified response 70% of the time. The HTTP client uses retry policies when the transaction service verifies partners.

## Valid Transaction Payload

```json
{
  "partnerId": "P-1001",
  "transactionReference": "TXN-99823",
  "amount": 250.00,
  "currency": "USD",
  "timestamp": "2024-05-10T14:30:00Z"
}
```

Validation rules:

- `partnerId` is required.
- `transactionReference` is required.
- `amount` is required and must be greater than `0`.
- `currency` is required and must be a valid ISO currency code.
- `timestamp` is required.

## Signature Troubleshooting

If the consumer logs `InvalidSignature`, check these first:

- Restart the API after code changes so it is not serving an old build.
- Generate and submit with the exact same JSON body.
- Do not pretty-print one request and minify the other.
- Send the header as `X-Partner-Signature`.
- Use either `sha256=<hash>` or the raw `<hash>` value.
- In PowerShell, use `curl.exe`; `curl` can alias to `Invoke-WebRequest`.

## Run Tests

```bash
dotnet test PartnerIntegrationBFF.sln
```

If the API is currently running from `bin/Debug`, Windows may lock the DLL and block build/test output. Stop the running API first, then rerun the tests.

## Notes

- The mock partner verification API is intentionally hosted in the same service for the exercise.
- Webhook ingestion returns quickly and pushes processing to RabbitMQ.
- The raw request body is preserved because HMAC verification must be byte-for-byte consistent with what the partner signed.
