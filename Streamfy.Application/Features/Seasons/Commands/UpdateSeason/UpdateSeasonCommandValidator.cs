using FluentValidation;

namespace Streamfy.Application.Features.Seasons.Commands.UpdateSeason
{
    public class UpdateSeasonCommandValidator
        : AbstractValidator<UpdateSeasonCommand>
    {
        public UpdateSeasonCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0);

            RuleFor(x => x.Number)
                .GreaterThan(0);
        }
    }
}