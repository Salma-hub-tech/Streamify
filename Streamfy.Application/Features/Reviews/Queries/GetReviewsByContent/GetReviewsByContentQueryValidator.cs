using FluentValidation;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Reviews.Queries.GetReviewsByContent;

public class GetReviewsByContentQueryValidator
    : AbstractValidator<GetReviewsByContentQuery>
{
    public GetReviewsByContentQueryValidator(IContentRepository contentRepository)
    {
        RuleFor(x => x.ContentId)
    .GreaterThan(0)
    .MustAsync(async (contentId, cancellationToken) =>
        await contentRepository.ExistsAsync(contentId))
    .WithMessage("Content not found.");
    }
}