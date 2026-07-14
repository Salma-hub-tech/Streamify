using MediatR;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Episodes.Commands.DeleteEpisode;

public class DeleteEpisodeCommandHandler
    : IRequestHandler<DeleteEpisodeCommand>
{
    private readonly IEpisodeRepository _repository;

    public DeleteEpisodeCommandHandler(IEpisodeRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(DeleteEpisodeCommand request, CancellationToken cancellationToken)
    {
        var episode = await _repository.GetByIdAsync(request.Id);

        if (episode is null)
            throw new Exception("Episode not found.");

        episode.SoftDelete();

        await _repository.UpdateAsync(episode);
    }
}