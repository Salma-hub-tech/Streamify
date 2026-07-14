namespace Streamfy.Application.Features.Plans.DTOs;

public record PlanDto(int Id, string Name, decimal Price, int DurationInDays, string Quality);