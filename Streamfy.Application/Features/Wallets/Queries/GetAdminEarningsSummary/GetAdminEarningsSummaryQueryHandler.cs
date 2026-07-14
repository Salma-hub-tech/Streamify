using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Wallets.DTOs;

namespace Streamfy.Application.Features.Wallets.Queries.GetAdminEarningsSummary
{
    public class GetAdminEarningsSummaryQueryHandler : IRequestHandler<GetAdminEarningsSummaryQuery, EarningsSummaryDto>
    {
        private readonly IWalletRepository _walletRepository;

        public GetAdminEarningsSummaryQueryHandler(IWalletRepository walletRepository)
        {
            _walletRepository = walletRepository;
        }

        public async Task<EarningsSummaryDto> Handle(GetAdminEarningsSummaryQuery request, CancellationToken cancellationToken)
        {
            var summary = await _walletRepository.GetEarningsSummaryAsync();

            return summary ?? new EarningsSummaryDto();
        }
    }
}