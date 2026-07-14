using FluentValidation;

namespace Streamfy.Application.Features.Seasons.Commands.DeleteSeason;

public class DeleteSeasonCommandValidator
    : AbstractValidator<DeleteSeasonCommand>
{
    public DeleteSeasonCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
    }
}