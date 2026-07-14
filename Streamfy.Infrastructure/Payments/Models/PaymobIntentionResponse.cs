using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Streamfy.Infrastructure.Payments.Models;

public class PaymobIntentionResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("intention_order_id")]
    public long IntentionOrderId { get; set; }

    [JsonPropertyName("client_secret")]
    public string ClientSecret { get; set; } = string.Empty;

    [JsonPropertyName("payment_keys")]
    public List<PaymentKeyResponse> PaymentKeys { get; set; } = new List<PaymentKeyResponse>();
}

public class PaymentKeyResponse
{
    [JsonPropertyName("key")]
    public string Key { get; set; } = string.Empty;

    [JsonPropertyName("redirection_url")]
    public string RedirectionUrl { get; set; } = string.Empty;
}