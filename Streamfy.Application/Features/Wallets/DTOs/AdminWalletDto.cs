namespace Streamfy.Application.Features.Wallets.Queries.GetAdminWallet
{
    public class AdminWalletDto
    {
        public decimal TotalBalance { get; set; }
        public string Currency { get; set; }
        public int TotalTransactions { get; set; }
    }
}