using MediatR;
using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Plans.Commands.UpdatePlan;

public sealed class UpdatePlanCommandHandler : IRequestHandler<UpdatePlanCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdatePlanCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdatePlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await _context.Plans.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (plan == null) return false;

        plan.UpdatePlan(request.Name, request.Price, request.DurationInDays, request.Quality);

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}