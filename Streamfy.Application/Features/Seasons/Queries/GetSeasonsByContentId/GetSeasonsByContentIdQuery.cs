using MediatR;
using Streamfy.Application.Features.Seasons.DTOs;

namespace Streamfy.Application.Features.Seasons.Queries.GetSeasonsByContentId;

public record GetSeasonsByContentIdQuery(int ContentId)
    : IRequest<List<SeasonDto>>;