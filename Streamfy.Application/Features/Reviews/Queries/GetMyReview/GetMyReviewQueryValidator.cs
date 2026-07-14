using FluentValidation;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Reviews.Queries.GetMyReview;

public class GetMyReviewQueryValidator : AbstractValidator<GetMyReviewQuery>
{
    public GetMyReviewQueryValidator(IContentRepository contentRepository)
    {
        RuleFor(x => x.ContentId)
            .GreaterThan(0);

        RuleFor(x => x.ContentId)
            .MustAsync(async (contentId, cancellationToken) =>
                await contentRepository.ExistsAsync(contentId))
            .WithMessage("Content not found.");
    }
}