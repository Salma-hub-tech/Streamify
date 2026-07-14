using MediatR;

namespace Streamfy.Application.Features.Plans.Queries.GetPlansList;

public sealed record GetPlansListQuery : IRequest<IEnumerable<PlanDto>>;

public sealed record PlanDto(int Id, string Name, decimal Price, int DurationInDays, string Quality);