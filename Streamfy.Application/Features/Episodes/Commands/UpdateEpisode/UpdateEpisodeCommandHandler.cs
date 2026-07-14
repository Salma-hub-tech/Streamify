using MediatR;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Episodes.Commands.UpdateEpisode;

public class UpdateEpisodeCommandHandler
    : IRequestHandler<UpdateEpisodeCommand>
{
    private readonly IEpisodeRepository _repository;

    public UpdateEpisodeCommandHandler(IEpisodeRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(UpdateEpisodeCommand request, CancellationToken cancellationToken)
    {
        var episode = await _repository.GetByIdAsync(request.Id);

        if (episode is null)
            throw new Exception("Episode not found.");

        episode.Update(
            request.Title,
            request.VideoUrl,
            request.DurationMinutes,
            request.EpisodeNumber);

        await _repository.UpdateAsync(episode);
    }
}