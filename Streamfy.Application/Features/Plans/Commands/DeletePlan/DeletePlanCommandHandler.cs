using MediatR;
using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Plans.Commands.DeletePlan;

public sealed class DeletePlanCommandHandler : IRequestHandler<DeletePlanCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeletePlanCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeletePlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await _context.Plans.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (plan == null) return false;

        _context.Plans.Remove(plan);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}