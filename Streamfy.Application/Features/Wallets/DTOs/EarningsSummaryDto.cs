namespace Streamfy.Application.Features.Wallets.DTOs
{
    public class EarningsSummaryDto
    {
        public decimal TotalEarnings { get; set; }
        public decimal MonthlyEarnings { get; set; }
        public int TotalTransactions { get; set; }
    }
}