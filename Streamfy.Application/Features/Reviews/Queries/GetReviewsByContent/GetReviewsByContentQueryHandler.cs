using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Reviews.DTOs;

namespace Streamfy.Application.Features.Reviews.Queries.GetReviewsByContent;

public class GetReviewsByContentQueryHandler
    : IRequestHandler<GetReviewsByContentQuery, List<ReviewDto>>
{
    private readonly IReviewRepository _repository;

    public GetReviewsByContentQueryHandler(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ReviewDto>> Handle(
        GetReviewsByContentQuery request,
        CancellationToken cancellationToken)
    {
        var reviews = await _repository.GetByContentIdAsync(request.ContentId);

        return reviews.Select(review => new ReviewDto
        {
            Id = review.Id,
            UserId = review.UserId,
            ContentId = review.ContentId,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt
        }).ToList();
    }
}