using MediatR;
using Streamfy.Application.Features.Reviews.DTOs;

namespace Streamfy.Application.Features.Reviews.Queries.GetMyReview;

public class GetMyReviewQuery : IRequest<ReviewDto?>
{
    public Guid UserId { get; set; }

    public int ContentId { get; set; }
}