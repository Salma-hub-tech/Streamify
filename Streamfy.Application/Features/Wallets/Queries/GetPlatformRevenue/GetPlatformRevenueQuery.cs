using MediatR;
using Streamfy.Application.Features.Wallets.DTOs;

namespace Streamfy.Application.Features.Wallets.Queries.GetPlatformRevenue
{
    public class GetPlatformRevenueQuery : IRequest<PlatformRevenueDto>
    {
    }
}