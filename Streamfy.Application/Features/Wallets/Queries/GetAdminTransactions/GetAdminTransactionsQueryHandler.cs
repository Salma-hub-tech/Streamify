using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Wallets.DTOs;

namespace Streamfy.Application.Features.Wallets.Queries.GetAdminTransactions;

public class GetAdminTransactionsQueryHandler
    : IRequestHandler<GetAdminTransactionsQuery, List<WalletTransactionDto>>
{
    private readonly IWalletRepository _walletRepository;

    public GetAdminTransactionsQueryHandler(IWalletRepository walletRepository)
    {
        _walletRepository = walletRepository;
    }

    public async Task<List<WalletTransactionDto>> Handle(
        GetAdminTransactionsQuery request,
        CancellationToken cancellationToken)
    {
        var transactions = await _walletRepository.GetAdminTransactionsAsync();

        return transactions.Select(t => new WalletTransactionDto
        {
            Id = t.Id,
            Amount = t.Amount,
            Status = t.Status,
            TransactionId = t.PaymentIntentionId,
            CreatedAt = t.CreatedAt,
            SubscriptionId = t.SubscriptionId,
            UserId = t.UserId
        }).ToList();
    }
}