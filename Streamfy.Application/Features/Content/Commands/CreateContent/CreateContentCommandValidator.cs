using FluentValidation;

namespace Streamfy.Application.Features.Content.Commands.CreateContent;

public class CreateContentCommandValidator : AbstractValidator<CreateContentCommand>
{
    public CreateContentCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required.")
            .MaximumLength(1000);

        RuleFor(x => x.ThumbnailUrl)
            .NotEmpty()
            .WithMessage("Thumbnail URL is required.")
            .MaximumLength(500);

        RuleFor(x => x.Type)
            .IsInEnum()
            .WithMessage("Invalid content type.");
    }
}