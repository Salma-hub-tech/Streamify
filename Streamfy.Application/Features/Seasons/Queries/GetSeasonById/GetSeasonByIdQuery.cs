using MediatR;
using Streamfy.Application.Features.Seasons.DTOs;

namespace Streamfy.Application.Features.Seasons.Queries.GetSeasonById;

public record GetSeasonByIdQuery(int Id) : IRequest<SeasonDto>;