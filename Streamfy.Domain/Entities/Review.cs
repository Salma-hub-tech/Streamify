using Streamfy.Domain.Common;

namespace Streamfy.Domain.Entities;

public class Review : BaseEntity
{
    public int Id { get; private set; }

    public Guid UserId { get; private set; }

    public int ContentId { get; private set; }

    public int Rating { get; private set; }

    public string Comment { get; private set; } = string.Empty;

    // Navigation Properties
    public User User { get; private set; } = null!;
    public Content Content { get; private set; } = null!;

    public Review(Guid userId, int contentId, int rating, string comment)
    {
        UserId = userId;
        ContentId = contentId;
        Rating = rating;
        Comment = comment;
    }

   
    public void Update(int rating, string comment)
    {
        Rating = rating;
        Comment = comment;
        UpdateTimestamp();
    }

    public void Delete()
    {
        SoftDelete();
    }
}