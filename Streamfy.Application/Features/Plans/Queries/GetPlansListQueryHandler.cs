using MediatR;
using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Plans.Queries.GetPlansList;

public sealed class GetPlansListQueryHandler : IRequestHandler<GetPlansListQuery, IEnumerable<PlanDto>>
{
    private readonly IApplicationDbContext _context;

    public GetPlansListQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<PlanDto>> Handle(GetPlansListQuery request, CancellationToken cancellationToken)
    {
        return await _context.Plans
            .AsNoTracking()
            .Select(p => new PlanDto(p.Id, p.Name, p.Price, p.DurationInDays, p.Quality))
            .ToListAsync(cancellationToken);
    }
}