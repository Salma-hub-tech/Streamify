using FluentValidation;

namespace Streamfy.Application.Features.Plans.Commands.CreatePlan;

public sealed class CreatePlanCommandValidator : AbstractValidator<CreatePlanCommand>
{
    public CreatePlanCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0.");
        RuleFor(x => x.DurationInDays).GreaterThan(0).WithMessage("Duration must be at least 1 day.");
        RuleFor(x => x.Quality).NotEmpty().WithMessage("Quality (e.g., HD, 4K) is required."); 
    }
}