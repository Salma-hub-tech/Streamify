using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Wallets.DTOs;
using Streamfy.Domain.Entities;
using Streamfy.Infrastructure.Persistence;

public class WalletRepository : IWalletRepository
{
    private readonly AppDbContext _context;

    public WalletRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<decimal> GetTotalBalanceAsync()
    {
        return await _context.Payments.SumAsync(p => p.Amount);
    }

    public async Task<EarningsSummaryDto> GetEarningsSummaryAsync()
    {
        var total = await _context.Payments.SumAsync(p => p.Amount);

        return new EarningsSummaryDto
        {
            TotalEarnings = total,
            MonthlyEarnings = total,
            TotalTransactions = await _context.Payments.CountAsync()
        };
    }

    public async Task<List<Payment>> GetAdminTransactionsAsync()
    {
        return await _context.Payments
            .Include(p => p.Subscription)
                .ThenInclude(s => s.Plan)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalPlatformRevenueAsync()
    {
        return await _context.Payments.SumAsync(p => p.Amount);
    }
}