namespace Streamfy.Application.Features.Episodes.DTOs;

public class EpisodeDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string VideoUrl { get; set; } = string.Empty;

    public int DurationMinutes { get; set; }

    public int EpisodeNumber { get; set; }

    public int SeasonId { get; set; }
}