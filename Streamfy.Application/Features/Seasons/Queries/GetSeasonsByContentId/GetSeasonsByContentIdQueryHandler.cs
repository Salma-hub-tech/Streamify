using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Seasons.DTOs;

namespace Streamfy.Application.Features.Seasons.Queries.GetSeasonsByContentId;

public class GetSeasonsByContentIdQueryHandler
    : IRequestHandler<GetSeasonsByContentIdQuery, List<SeasonDto>>
{
    private readonly ISeasonRepository _repository;

    public GetSeasonsByContentIdQueryHandler(ISeasonRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<SeasonDto>> Handle(
        GetSeasonsByContentIdQuery request,
        CancellationToken cancellationToken)
    {
        var seasons = await _repository.GetByContentIdAsync(request.ContentId);

        return seasons.Select(s => new SeasonDto
        {
            Id = s.Id,
            Number = s.Number,
            ContentId = s.ContentId
        }).ToList();
    }
}