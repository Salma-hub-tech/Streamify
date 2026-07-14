namespace Streamfy.Infrastructure.Models;

public class PaymobSettings
{
    public string BaseUrl { get; set; } = string.Empty;


    public string SecretKey { get; set; } = string.Empty;

    public string PublicKey { get; set; } = string.Empty;

    public int IntegrationId { get; set; }


    public string HmacSecret { get; set; } = string.Empty;
}