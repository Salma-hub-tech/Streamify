using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Reviews.DTOs;

namespace Streamfy.Application.Features.Reviews.Queries.GetReviewById;

public class GetReviewByIdQueryHandler
    : IRequestHandler<GetReviewByIdQuery, ReviewDto?>
{
    private readonly IReviewRepository _repository;

    public GetReviewByIdQueryHandler(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task<ReviewDto?> Handle(
        GetReviewByIdQuery request,
        CancellationToken cancellationToken)
    {
        var review = await _repository.GetByIdAsync(request.Id);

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