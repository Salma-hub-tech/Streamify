using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Domain.Entities;

namespace Streamfy.Application.Features.Reviews.Commands.CreateReview;

public class CreateReviewCommandHandler
    : IRequestHandler<CreateReviewCommand, int>
{
    private readonly IReviewRepository _repository;

    public CreateReviewCommandHandler(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(
        CreateReviewCommand request,
        CancellationToken cancellationToken)
    {
        var review = new Review(
            request.UserId,
            request.ContentId,
            request.Rating,
            request.Comment);

        await _repository.AddAsync(review);

        return review.Id;
    }
}