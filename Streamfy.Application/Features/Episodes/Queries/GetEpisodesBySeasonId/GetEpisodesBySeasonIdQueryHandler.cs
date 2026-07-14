using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Episodes.DTOs;

namespace Streamfy.Application.Features.Episodes.Queries.GetEpisodesBySeasonId;

public class GetEpisodesBySeasonIdQueryHandler
    : IRequestHandler<GetEpisodesBySeasonIdQuery, List<EpisodeDto>>
{
    private readonly IEpisodeRepository _repository;

    public GetEpisodesBySeasonIdQueryHandler(IEpisodeRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<EpisodeDto>> Handle(
        GetEpisodesBySeasonIdQuery request,
        CancellationToken cancellationToken)
    {
        var episodes = await _repository.GetBySeasonIdAsync(request.SeasonId);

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