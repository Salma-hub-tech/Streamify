using MediatR;

namespace Streamfy.Application.Features.Episodes.Commands.UpdateEpisode;

public class UpdateEpisodeCommand : IRequest
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string VideoUrl { get; set; } = string.Empty;

    public int DurationMinutes { get; set; }

    public int EpisodeNumber { get; set; }
}