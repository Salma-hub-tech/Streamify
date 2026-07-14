using MediatR;

namespace Streamfy.Application.Features.Plans.Commands.CreatePlan;

public sealed record CreatePlanCommand(
    string Name,
    decimal Price,
    int DurationInDays,
    string Quality 
) : IRequest<int>;