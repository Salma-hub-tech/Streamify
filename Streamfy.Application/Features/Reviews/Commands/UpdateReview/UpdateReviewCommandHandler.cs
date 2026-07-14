using MediatR;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Reviews.Commands.UpdateReview;

public class UpdateReviewCommandHandler
    : IRequestHandler<UpdateReviewCommand>
{
    private readonly IReviewRepository _repository;

    public UpdateReviewCommandHandler(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(
        UpdateReviewCommand request,
        CancellationToken cancellationToken)
    {
        var review = await _repository.GetByIdAsync(request.Id);

        if (review is null)
            throw new Exception("Review not found.");

        if (review.UserId != request.UserId)
            throw new UnauthorizedAccessException("You can only update your own review.");

        review.Update(request.Rating, request.Comment);

        await _repository.UpdateAsync(review);
    }
}