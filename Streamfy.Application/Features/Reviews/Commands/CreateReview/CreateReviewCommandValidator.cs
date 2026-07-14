using FluentValidation;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Reviews.Commands.CreateReview;

public class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
{
    public CreateReviewCommandValidator(
    IReviewRepository reviewRepository,
    IContentRepository contentRepository)
    {
        RuleFor(x => x.ContentId)
            .MustAsync(async (contentId, cancellation) =>
                await contentRepository.ExistsAsync(contentId))
            .WithMessage("Content not found.");

        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5);

        RuleFor(x => x.Comment)
            .MaximumLength(1000);

        RuleFor(x => x)
            .MustAsync(async (command, cancellation) =>
                !await reviewRepository.HasUserReviewedAsync(command.UserId, command.ContentId))
            .WithMessage("You have already reviewed this content.");
    }
}