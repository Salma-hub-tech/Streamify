using MediatR;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Wallets.Queries.GetAdminWallet
{
    public class GetAdminWalletQueryHandler : IRequestHandler<GetAdminWalletQuery, AdminWalletDto>
    {
        private readonly IWalletRepository _walletRepository;

        public GetAdminWalletQueryHandler(IWalletRepository walletRepository)
        {
            _walletRepository = walletRepository;
        }

        public async Task<AdminWalletDto> Handle(GetAdminWalletQuery request, CancellationToken cancellationToken)
        {
            var balance = await _walletRepository.GetTotalBalanceAsync();
            return new AdminWalletDto { TotalBalance = balance, Currency = "USD" };
        }
    }
}