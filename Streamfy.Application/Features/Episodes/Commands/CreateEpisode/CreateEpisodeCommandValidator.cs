using FluentValidation;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Episodes.Commands.CreateEpisode;

public class CreateEpisodeCommandValidator
    : AbstractValidator<CreateEpisodeCommand>
{
    public CreateEpisodeCommandValidator(IEpisodeRepository repository)
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(250);

        RuleFor(x => x.VideoUrl)
            .NotEmpty();

        RuleFor(x => x.DurationMinutes)
            .GreaterThan(0);

        RuleFor(x => x.EpisodeNumber)
            .GreaterThan(0);

        RuleFor(x => x.SeasonId)
            .GreaterThan(0);

        RuleFor(x => x)
            .MustAsync(async (command, cancellation) =>
                !await repository.EpisodeNumberExistsAsync(
                    command.SeasonId,
                    command.EpisodeNumber))
            .WithMessage("Episode number already exists in this season.");
    }
}