using FluentValidation;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Seasons.Commands.CreateSeason;

public class CreateSeasonCommandValidator
    : AbstractValidator<CreateSeasonCommand>
{
    public CreateSeasonCommandValidator(ISeasonRepository repository)
    {
        RuleFor(x => x.Number)
            .GreaterThan(0);

        RuleFor(x => x.ContentId)
            .GreaterThan(0);

        RuleFor(x => x)
            .MustAsync(async (command, cancellation) =>
                !await repository.SeasonNumberExistsAsync(
                    command.ContentId,
                    command.Number))
            .WithMessage("This season already exists for this content.");
    }
}