using MediatR;

namespace Streamfy.Application.Features.Reviews.Commands.UpdateReview;

public class UpdateReviewCommand : IRequest
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    public int Rating { get; set; }

    public string Comment { get; set; } = string.Empty;
}