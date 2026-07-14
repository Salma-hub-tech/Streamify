using Streamfy.Domain.Common;

namespace Streamfy.Domain.Entities;

public class Episode : BaseEntity
{
    public string Title { get; private set; } = string.Empty;

    public string VideoUrl { get; private set; } = string.Empty;

    public int DurationMinutes { get; private set; }

    public int EpisodeNumber { get; private set; }

    public int SeasonId { get; private set; }

    public Season Season { get; private set; } = null!;

    public Episode(
        string title,
        string videoUrl,
        int durationMinutes,
        int episodeNumber,
        int seasonId)
    {
        Title = title;
        VideoUrl = videoUrl;
        DurationMinutes = durationMinutes;
        EpisodeNumber = episodeNumber;
        SeasonId = seasonId;
    }

    public void Update(
        string title,
        string videoUrl,
        int durationMinutes,
        int episodeNumber)
    {
        Title = title;
        VideoUrl = videoUrl;
        DurationMinutes = durationMinutes;
        EpisodeNumber = episodeNumber;

        UpdateTimestamp();
    }
}