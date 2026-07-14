using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Seasons.DTOs;

namespace Streamfy.Application.Features.Seasons.Queries.GetAllSeasons;

public class GetAllSeasonsQueryHandler
    : IRequestHandler<GetAllSeasonsQuery, List<SeasonDto>>
{
    private readonly ISeasonRepository _repository;

    public GetAllSeasonsQueryHandler(ISeasonRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<SeasonDto>> Handle(
        GetAllSeasonsQuery request,
        CancellationToken cancellationToken)
    {
        var seasons = await _repository.GetAllAsync();

        return seasons.Select(s => new SeasonDto
        {
            Id = s.Id,
            Number = s.Number,
            ContentId = s.ContentId
        }).ToList();
    }
}