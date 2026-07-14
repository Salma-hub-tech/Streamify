using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Domain.Entities;

namespace Streamfy.Application.Features.Plans.Commands.CreatePlan;

public sealed class CreatePlanCommandHandler : IRequestHandler<CreatePlanCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreatePlanCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreatePlanCommand request, CancellationToken cancellationToken)
    {
        var plan = new Plan(request.Name, request.Price, request.DurationInDays, request.Quality);

        await _context.Plans.AddAsync(plan, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return plan.Id;
    }
}