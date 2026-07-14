using FluentValidation;

namespace Streamfy.Application.Features.Content.Queries.GetContentById;

public class GetContentByIdQueryValidator : AbstractValidator<GetContentByIdQuery>
{
    public GetContentByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Invalid content id.");
    }
}