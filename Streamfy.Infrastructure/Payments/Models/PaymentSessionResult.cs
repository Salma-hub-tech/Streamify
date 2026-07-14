namespace Streamfy.Application.Common.Models;

public class PaymentSessionResult
{
    public bool Success { get; set; }

    public string? CheckoutUrl { get; set; }

    public string? TransactionId { get; set; }

    public string? ErrorMessage { get; set; }
}