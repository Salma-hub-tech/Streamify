using FluentValidation;

namespace Streamfy.Application.Features.Content.Commands.DeleteContent;

public class DeleteContentCommandValidator : AbstractValidator<DeleteContentCommand>
{
    public DeleteContentCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Invalid content id.");
    }
}