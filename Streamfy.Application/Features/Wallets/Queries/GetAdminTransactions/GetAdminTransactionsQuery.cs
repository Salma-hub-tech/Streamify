using MediatR;
using Streamfy.Application.Features.Wallets.DTOs;

namespace Streamfy.Application.Features.Wallets.Queries.GetAdminTransactions
{
    public class GetAdminTransactionsQuery : IRequest<List<WalletTransactionDto>>
    {
    }
}