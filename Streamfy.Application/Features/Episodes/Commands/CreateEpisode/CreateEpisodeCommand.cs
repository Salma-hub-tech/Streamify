using MediatR;

namespace Streamfy.Application.Features.Episodes.Commands.CreateEpisode;

public class CreateEpisodeCommand : IRequest<int>
{
    public string Title { get; set; } = string.Empty;

    public string VideoUrl { get; set; } = string.Empty;

    public int DurationMinutes { get; set; }

    public int EpisodeNumber { get; set; }

    public int SeasonId { get; set; }
}