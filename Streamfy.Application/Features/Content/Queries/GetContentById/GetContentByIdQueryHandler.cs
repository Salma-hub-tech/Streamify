using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Content.DTOs;

namespace Streamfy.Application.Features.Content.Queries.GetContentById;

public class GetContentByIdQueryHandler : IRequestHandler<GetContentByIdQuery, ContentDto?>
{
    private readonly IContentRepository _contentRepository;

    public GetContentByIdQueryHandler(IContentRepository contentRepository)
    {
        _contentRepository = contentRepository;
    }

    public async Task<ContentDto?> Handle(GetContentByIdQuery request, CancellationToken cancellationToken)
    {
        var content = await _contentRepository.GetByIdAsync(request.Id);

        if (content == null)
            return null;

        return new ContentDto
        {
            Id = content.Id,
            Title = content.Title,
            Description = content.Description,
            ThumbnailUrl = content.ThumbnailUrl,
            Type = content.Type
        };
    }
}