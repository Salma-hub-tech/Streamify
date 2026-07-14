using Streamfy.Domain.Common;
using Streamfy.Domain.Enums;

namespace Streamfy.Domain.Entities;
public class Content : BaseEntity
{
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string ThumbnailUrl { get; private set; } = string.Empty;
    public ContentType Type { get; private set; }

    public ICollection<Season> Seasons { get; private set; } = new List<Season>();
    public ICollection<Review> Reviews { get; private set; } = new List<Review>();

    public Content(string title, string description, string thumbnailUrl, ContentType type)
    {
        Title = title;
        Description = description;
        ThumbnailUrl = thumbnailUrl;
        Type = type;
    }

    public void Update(
    string title,
    string description,
    string thumbnailUrl,
    ContentType type)
    {
        Title = title;
        Description = description;
        ThumbnailUrl = thumbnailUrl;
        Type = type;

        UpdateTimestamp();
    }
}