namespace PartnerIntegrationBFF.Application.Constants;

public static class PartnerTransactionValidationMessages
{
    public const string PartnerIdRequired = "PartnerId is required.";
    public const string TransactionReferenceRequired = "TransactionReference is required.";
    public const string AmountRequired = "Amount is required.";
    public const string AmountGreaterThanZero = "Amount must be greater than zero.";
    public const string CurrencyRequired = "Currency is required.";
    public const string CurrencyInvalid = "Currency must be a valid ISO 4217 currency code.";
    public const string TimestampRequired = "Timestamp is required.";
}
