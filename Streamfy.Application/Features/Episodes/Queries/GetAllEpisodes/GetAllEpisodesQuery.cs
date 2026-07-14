using MediatR;
using Streamfy.Application.Features.Episodes.DTOs;

namespace Streamfy.Application.Features.Episodes.Queries.GetAllEpisodes;

public record GetAllEpisodesQuery()
    : IRequest<List<EpisodeDto>>;