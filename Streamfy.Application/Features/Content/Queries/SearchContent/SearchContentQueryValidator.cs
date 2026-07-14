using FluentValidation;

namespace Streamfy.Application.Features.Content.Queries.SearchContent;

public class SearchContentQueryValidator
    : AbstractValidator<SearchContentQuery>
{
    public SearchContentQueryValidator()
    {
        RuleFor(x => x.Keyword)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100);
    }
}