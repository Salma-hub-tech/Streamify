using MediatR;

namespace Streamfy.Application.Features.Reviews.Commands.DeleteReview;

public class DeleteReviewCommand : IRequest
{
    public int Id { get; set; }

    public Guid UserId { get; set; }
}