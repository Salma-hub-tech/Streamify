using MediatR;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Content.Commands.DeleteContent;

public class DeleteContentCommandHandler : IRequestHandler<DeleteContentCommand, bool>
{
    private readonly IContentRepository _contentRepository;

    public DeleteContentCommandHandler(IContentRepository contentRepository)
    {
        _contentRepository = contentRepository;
    }

    public async Task<bool> Handle(DeleteContentCommand request, CancellationToken cancellationToken)
    {
        var content = await _contentRepository.GetByIdAsync(request.Id);

        if (content is null)
            return false;

        await _contentRepository.DeleteAsync(content);

        return true;
    }
}