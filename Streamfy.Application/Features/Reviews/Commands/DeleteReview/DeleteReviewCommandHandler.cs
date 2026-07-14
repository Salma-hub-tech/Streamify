using MediatR;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Reviews.Commands.DeleteReview;

public class DeleteReviewCommandHandler
    : IRequestHandler<DeleteReviewCommand>
{
    private readonly IReviewRepository _repository;

    public DeleteReviewCommandHandler(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(
        DeleteReviewCommand request,
        CancellationToken cancellationToken)
    {
        var review = await _repository.GetByIdAsync(request.Id);

        if (review is null)
            throw new Exception("Review not found.");

        if (review.UserId != request.UserId)
            throw new UnauthorizedAccessException("You can only delete your own review.");

        review.Delete();

        await _repository.UpdateAsync(review);
    }
}