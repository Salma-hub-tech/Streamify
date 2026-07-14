using Streamfy.Application.Features.Wallets.DTOs;
using Streamfy.Domain.Entities;

namespace Streamfy.Application.Common.Interfaces;

public interface IWalletRepository
{
    Task<decimal> GetTotalBalanceAsync();
    Task<List<Payment>> GetAdminTransactionsAsync();
    Task<decimal> GetTotalPlatformRevenueAsync();
    Task<EarningsSummaryDto> GetEarningsSummaryAsync();
}