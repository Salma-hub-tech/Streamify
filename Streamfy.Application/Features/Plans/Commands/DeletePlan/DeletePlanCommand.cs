using MediatR;

namespace Streamfy.Application.Features.Plans.Commands.DeletePlan;

public sealed record DeletePlanCommand(int Id) : IRequest<bool>;