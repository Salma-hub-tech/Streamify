using MediatR;
using Streamfy.Application.Features.Wallets.DTOs;

namespace Streamfy.Application.Features.Wallets.Queries.GetAdminEarningsSummary
{
    public class GetAdminEarningsSummaryQuery : IRequest<EarningsSummaryDto>
    {
    }
}