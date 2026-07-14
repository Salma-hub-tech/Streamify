using System.Text.Json.Serialization;

public class BillingDataRequest
{
    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("phone_number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [JsonPropertyName("apartment")]
    public string Apartment { get; set; } = "NA";

    [JsonPropertyName("floor")]
    public string Floor { get; set; } = "NA";

    [JsonPropertyName("street")]
    public string Street { get; set; } = "NA";

    [JsonPropertyName("building")]
    public string Building { get; set; } = "NA";

    [JsonPropertyName("city")]
    public string City { get; set; } = "Cairo";

    [JsonPropertyName("state")]
    public string State { get; set; } = "Cairo";

    [JsonPropertyName("country")]
    public string Country { get; set; } = "EG";

    [JsonPropertyName("postal_code")]
    public string PostalCode { get; set; } = "11511";
}