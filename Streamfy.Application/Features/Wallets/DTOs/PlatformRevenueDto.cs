namespace Streamfy.Application.Features.Wallets.DTOs
{
    public class PlatformRevenueDto
    {
        public decimal TotalRevenue { get; set; }
        public string Currency { get; set; } = "USD";
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}