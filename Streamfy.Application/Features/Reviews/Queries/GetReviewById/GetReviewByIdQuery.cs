using MediatR;
using Streamfy.Application.Features.Reviews.DTOs;

namespace Streamfy.Application.Features.Reviews.Queries.GetReviewById;

public class GetReviewByIdQuery : IRequest<ReviewDto?>
{
    public int Id { get; set; }
}