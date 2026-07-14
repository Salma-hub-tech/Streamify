using Streamfy.Domain.Common;

namespace Streamfy.Domain.Entities;

public class Season : BaseEntity
{
    public int Number { get; private set; }
    public int ContentId { get; private set; }

    // Navigation Properties
    public Content Content { get; private set; } = null!;
    public ICollection<Episode> Episodes { get; private set; } = new List<Episode>();

    public Season(int number, int contentId)
    {
        Number = number;
        ContentId = contentId;
    }

    public void AddEpisode(Episode episode)
    {
        Episodes.Add(episode);
    }

    public void Update(int number)
    {
        Number = number;
        UpdateTimestamp();
    }
}