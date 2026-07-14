using FluentValidation;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Reviews.Queries.GetAverageRating;

public class GetAverageRatingQueryValidator
    : AbstractValidator<GetAverageRatingQuery>
{
    public GetAverageRatingQueryValidator(IContentRepository contentRepository)
    {
        RuleFor(x => x.ContentId)
            .MustAsync(async (id, cancellation) =>
                await contentRepository.ExistsAsync(id))
            .WithMessage("Content not found.");
    }
}