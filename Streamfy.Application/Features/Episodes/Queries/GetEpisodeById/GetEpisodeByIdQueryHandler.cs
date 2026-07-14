using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Episodes.DTOs;

namespace Streamfy.Application.Features.Episodes.Queries.GetEpisodeById;

public class GetEpisodeByIdQueryHandler
    : IRequestHandler<GetEpisodeByIdQuery, EpisodeDto>
{
    private readonly IEpisodeRepository _repository;

    public GetEpisodeByIdQueryHandler(IEpisodeRepository repository)
    {
        _repository = repository;
    }

    public async Task<EpisodeDto> Handle(
        GetEpisodeByIdQuery request,
        CancellationToken cancellationToken)
    {
        var episode = await _repository.GetByIdAsync(request.Id);

        if (episode is null)
            throw new Exception("Episode not found.");

        return new EpisodeDto
        {
            Id = episode.Id,
            Title = episode.Title,
            VideoUrl = episode.VideoUrl,
            DurationMinutes = episode.DurationMinutes,
            EpisodeNumber = episode.EpisodeNumber,
            SeasonId = episode.SeasonId
        };
    }
}