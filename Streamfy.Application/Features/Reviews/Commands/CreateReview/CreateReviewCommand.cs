using MediatR;

public class CreateReviewCommand : IRequest<int>
{
    public Guid UserId { get; set; }

    public int ContentId { get; set; }

    public int Rating { get; set; }

    public string Comment { get; set; } = string.Empty;
}