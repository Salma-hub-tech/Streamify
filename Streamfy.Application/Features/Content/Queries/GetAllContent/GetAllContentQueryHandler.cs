using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Content.DTOs;

namespace Streamfy.Application.Features.Content.Queries.GetAllContent;

public class GetAllContentQueryHandler : IRequestHandler<GetAllContentQuery, List<ContentDto>>
{
    private readonly IContentRepository _contentRepository;

    public GetAllContentQueryHandler(IContentRepository contentRepository)
    {
        _contentRepository = contentRepository;
    }

    public async Task<List<ContentDto>> Handle(GetAllContentQuery request, CancellationToken cancellationToken)
    {
        var contents = await _contentRepository.GetAllAsync();

        return contents.Select(content => new ContentDto
        {
            Id = content.Id,
            Title = content.Title,
            Description = content.Description,
            ThumbnailUrl = content.ThumbnailUrl,
            Type = content.Type
        }).ToList();
    }
}