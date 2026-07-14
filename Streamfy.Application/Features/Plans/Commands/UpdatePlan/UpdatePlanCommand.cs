using MediatR;

namespace Streamfy.Application.Features.Plans.Commands.UpdatePlan;

public sealed record UpdatePlanCommand(
    int Id,
    string Name,
    decimal Price,
    int DurationInDays,
    string Quality
) : IRequest<bool>; 