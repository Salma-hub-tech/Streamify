using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Wallets.DTOs;

namespace Streamfy.Application.Features.Wallets.Queries.GetPlatformRevenue
{
    public class GetPlatformRevenueQueryHandler : IRequestHandler<GetPlatformRevenueQuery, PlatformRevenueDto>
    {
        private readonly IWalletRepository _walletRepository;

        public GetPlatformRevenueQueryHandler(IWalletRepository walletRepository)
        {
            _walletRepository = walletRepository;
        }

        public async Task<PlatformRevenueDto> Handle(GetPlatformRevenueQuery request, CancellationToken cancellationToken)
        {
            var totalRevenue = await _walletRepository.GetTotalPlatformRevenueAsync();

            return new PlatformRevenueDto
            {
                TotalRevenue = totalRevenue,
                LastUpdated = DateTime.UtcNow
            };
        }
    }
}