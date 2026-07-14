using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Reviews.DTOs;

namespace Streamfy.Application.Features.Reviews.Queries.GetAverageRating;

public class GetAverageRatingQueryHandler
    : IRequestHandler<GetAverageRatingQuery, AverageRatingDto>
{
    private readonly IReviewRepository _repository;

    public GetAverageRatingQueryHandler(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task<AverageRatingDto> Handle(
        GetAverageRatingQuery request,
        CancellationToken cancellationToken)
    {
        var averageRating = await _repository.GetAverageRatingAsync(request.ContentId);

        var totalReviews = await _repository.GetTotalReviewsAsync(request.ContentId);

        return new AverageRatingDto
        {
            AverageRating = Math.Round(averageRating, 1),
            TotalReviews = totalReviews
        };
    }
}