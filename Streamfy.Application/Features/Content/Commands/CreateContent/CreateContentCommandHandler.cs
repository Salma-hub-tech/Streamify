using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Domain.Entities;

namespace Streamfy.Application.Features.Content.Commands.CreateContent;

public class CreateContentCommandHandler : IRequestHandler<CreateContentCommand, int>
{
    private readonly IContentRepository _contentRepository;

    public CreateContentCommandHandler(IContentRepository contentRepository)
    {
        _contentRepository = contentRepository;
    }

    public async Task<int> Handle(CreateContentCommand request, CancellationToken cancellationToken)
    {
        var content = new Domain.Entities.Content(
            request.Title,
            request.Description,
            request.ThumbnailUrl,
            request.Type
        );

        await _contentRepository.AddAsync(content);

        return content.Id;
    }
}