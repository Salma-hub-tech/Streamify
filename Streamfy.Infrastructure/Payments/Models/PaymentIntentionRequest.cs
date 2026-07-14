using System.Text.Json.Serialization;

namespace Streamfy.Infrastructure.Payments.Models;

public class PaymobIntentionRequest
{
    [JsonPropertyName("amount")]
    public int Amount { get; set; }

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "EGP";

    [JsonPropertyName("payment_methods")]
    public int[] PaymentMethods { get; set; } = [];

    [JsonPropertyName("items")]
    public List<ItemRequest> Items { get; set; } = [];

    [JsonPropertyName("billing_data")]
    public BillingDataRequest BillingData { get; set; } = new();
}