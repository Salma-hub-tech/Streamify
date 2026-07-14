using MediatR;
using Streamfy.Application.Features.Reviews.DTOs;

namespace Streamfy.Application.Features.Reviews.Queries.GetReviewsByContent;

public class GetReviewsByContentQuery : IRequest<List<ReviewDto>>
{
    public int ContentId { get; set; }
}