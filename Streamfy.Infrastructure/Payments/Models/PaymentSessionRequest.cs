public class PaymentSessionRequest
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EGP";
    public string CustomerEmail { get; set; } = string.Empty;
}