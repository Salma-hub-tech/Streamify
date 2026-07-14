using FluentValidation;

namespace Streamfy.Application.Features.Episodes.Commands.UpdateEpisode;

public class UpdateEpisodeCommandValidator
    : AbstractValidator<UpdateEpisodeCommand>
{
    public UpdateEpisodeCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(250);

        RuleFor(x => x.VideoUrl)
            .NotEmpty();

        RuleFor(x => x.DurationMinutes)
            .GreaterThan(0);

        RuleFor(x => x.EpisodeNumber)
            .GreaterThan(0);
    }
}