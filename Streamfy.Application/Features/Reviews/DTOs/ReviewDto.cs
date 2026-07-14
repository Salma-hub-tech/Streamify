namespace Streamfy.Application.Features.Reviews.DTOs;

public class ReviewDto
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    public int ContentId { get; set; }

    public int Rating { get; set; }

    public string Comment { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}