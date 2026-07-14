using MediatR;
using Streamfy.Application.Features.Wallets.DTOs;

namespace Streamfy.Application.Features.Wallets.Queries.GetAdminWallet
{
    public class GetAdminWalletQuery : IRequest<AdminWalletDto>
    {
    }
}