using MediatR;
using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Subscriptions.DTOs;

namespace Streamfy.Application.Features.Subscriptions.Queries.GetSubscriptions;

public sealed class GetSubscriptionsQueryHandler : IRequestHandler<GetSubscriptionsQuery, List<SubscriptionDto>>
{
    private readonly IApplicationDbContext _context;

    public GetSubscriptionsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<SubscriptionDto>> Handle(GetSubscriptionsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Subscriptions
            .AsNoTracking()
            .Include(s => s.Plan)
            .Select(s => new SubscriptionDto(
                s.Id,
                s.User.FullName, 
                s.Plan.Name,     
                s.StartDate,
                s.EndDate,
                s.SubscriptionStatus.ToString()
            ))
            .ToListAsync(cancellationToken);
    }
}