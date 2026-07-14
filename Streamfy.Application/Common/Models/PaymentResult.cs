namespace Streamfy.Application.Common.Models;

public class PaymentResult
{
    public bool IsSuccess { get; set; }

    public string? Message { get; set; }

    public string? TransactionId { get; set; }

    public long IntentionOrderId { get; set; }

    public string? PaymentUrl { get; set; }
}