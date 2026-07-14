using MediatR;
using Streamfy.Application.Features.Episodes.DTOs;

namespace Streamfy.Application.Features.Episodes.Queries.GetEpisodesBySeasonId;

public record GetEpisodesBySeasonIdQuery(int SeasonId)
    : IRequest<List<EpisodeDto>>;