using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Reviews.DTOs;

namespace Streamfy.Application.Features.Reviews.Queries.GetMyReview;

public class GetMyReviewQueryHandler
    : IRequestHandler<GetMyReviewQuery, ReviewDto?>
{
    private readonly IReviewRepository _repository;

    public GetMyReviewQueryHandler(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task<ReviewDto?> Handle(
        GetMyReviewQuery request,
        CancellationToken cancellationToken)
    {
        var review = await _repository.GetUserReviewAsync(
            request.UserId,
            request.ContentId);

        if (review is null)
            return null;

        return new ReviewDto
        {
            Id = review.Id,
            UserId = review.UserId,
            ContentId = review.ContentId,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt
        };
    }
}