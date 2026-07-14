using MediatR;
using Streamfy.Application.Features.Reviews.DTOs;

namespace Streamfy.Application.Features.Reviews.Queries.GetAverageRating;

public class GetAverageRatingQuery : IRequest<AverageRatingDto>
{
    public int ContentId { get; set; }
}