using MediatR;
using Streamfy.Application.Features.Seasons.DTOs;

namespace Streamfy.Application.Features.Seasons.Queries.GetAllSeasons;

public record GetAllSeasonsQuery()
    : IRequest<List<SeasonDto>>;