using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Domain.Entities;

namespace Streamfy.Application.Features.Episodes.Commands.CreateEpisode;

public class CreateEpisodeCommandHandler
    : IRequestHandler<CreateEpisodeCommand, int>
{
    private readonly IEpisodeRepository _repository;

    public CreateEpisodeCommandHandler(IEpisodeRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(
        CreateEpisodeCommand request,
        CancellationToken cancellationToken)
    {
        var episode = new Episode(
            request.Title,
            request.VideoUrl,
            request.DurationMinutes,
            request.EpisodeNumber,
            request.SeasonId);

        await _repository.AddAsync(episode);

        return episode.Id;
    }
}