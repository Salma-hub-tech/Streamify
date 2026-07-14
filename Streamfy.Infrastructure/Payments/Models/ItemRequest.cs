using System.Text.Json.Serialization;

namespace Streamfy.Infrastructure.Payments.Models;

public class ItemRequest
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("amount")]
    public int Amount { get; set; }

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }
}