using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Content.DTOs;

namespace Streamfy.Application.Features.Content.Queries.SearchContent;

public class SearchContentQueryHandler
    : IRequestHandler<SearchContentQuery, List<ContentDto>>
{
    private readonly IContentRepository _repository;

    public SearchContentQueryHandler(IContentRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ContentDto>> Handle(
        SearchContentQuery request,
        CancellationToken cancellationToken)
    {
        var contents = await _repository.SearchAsync(request.Keyword);

        return contents.Select(c => new ContentDto
        {
            Id = c.Id,
            Title = c.Title,
            Description = c.Description,
            ThumbnailUrl = c.ThumbnailUrl,
            Type = c.Type
        }).ToList();
    }
}