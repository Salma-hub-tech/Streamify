using MediatR;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Content.Commands.UpdateContent;

public class UpdateContentCommandHandler : IRequestHandler<UpdateContentCommand, bool>
{
    private readonly IContentRepository _contentRepository;

    public UpdateContentCommandHandler(IContentRepository contentRepository)
    {
        _contentRepository = contentRepository;
    }

    public async Task<bool> Handle(UpdateContentCommand request, CancellationToken cancellationToken)
    {
        var content = await _contentRepository.GetByIdAsync(request.Id);

        if (content == null)
            return false;

        content.Update(
            request.Title,
            request.Description,
            request.ThumbnailUrl,
            request.Type);

        await _contentRepository.UpdateAsync(content);

        return true;
    }
}