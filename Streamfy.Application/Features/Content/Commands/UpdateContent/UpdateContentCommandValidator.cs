using FluentValidation;

namespace Streamfy.Application.Features.Content.Commands.UpdateContent;

public class UpdateContentCommandValidator : AbstractValidator<UpdateContentCommand>
{
    public UpdateContentCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty();

        RuleFor(x => x.ThumbnailUrl)
            .NotEmpty();

        RuleFor(x => x.Type)
            .IsInEnum();
    }
}