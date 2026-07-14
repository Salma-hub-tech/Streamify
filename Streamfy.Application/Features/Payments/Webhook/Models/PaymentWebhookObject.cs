using System.Text.Json.Serialization;

namespace Streamfy.Infrastructure.Payments.Models;

public class PaymentWebhookObject
{
    public long Id { get; set; }

    public bool Pending { get; set; }

    public int AmountCents { get; set; }

    public bool Success { get; set; }

    public int IntegrationId { get; set; }

    public bool Is3dSecure { get; set; }

    public bool IsAuth { get; set; }

    public bool IsCapture { get; set; }

    public bool IsRefunded { get; set; }

    public bool IsStandalonePayment { get; set; }

    public bool IsVoided { get; set; }

    public bool ErrorOccured { get; set; }

    public bool HasParentTransaction { get; set; }

    public string Currency { get; set; } = string.Empty;

    public string CreatedAt { get; set; } = string.Empty;

    public int Owner { get; set; }

    public PaymentOrder Order { get; set; } = default!;

    public SourceData SourceData { get; set; } = default!;
}