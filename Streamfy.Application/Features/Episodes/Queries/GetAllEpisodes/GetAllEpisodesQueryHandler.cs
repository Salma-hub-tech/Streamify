using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Episodes.DTOs;

namespace Streamfy.Application.Features.Episodes.Queries.GetAllEpisodes;

public class GetAllEpisodesQueryHandler
    : IRequestHandler<GetAllEpisodesQuery, List<EpisodeDto>>
{
    private readonly IEpisodeRepository _repository;

    public GetAllEpisodesQueryHandler(IEpisodeRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<EpisodeDto>> Handle(
        GetAllEpisodesQuery request,
        CancellationToken cancellationToken)
    {
        var episodes = await _repository.GetAllAsync();

        return episodes.Select(e => new EpisodeDto
        {
            Id = e.Id,
            Title = e.Title,
            VideoUrl = e.VideoUrl,
            DurationMinutes = e.DurationMinutes,
            EpisodeNumber = e.EpisodeNumber,
            SeasonId = e.SeasonId
        }).ToList();
    }
}