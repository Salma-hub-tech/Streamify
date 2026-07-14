using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Application.Features.Seasons.DTOs;

namespace Streamfy.Application.Features.Seasons.Queries.GetSeasonById;

public class GetSeasonByIdQueryHandler
    : IRequestHandler<GetSeasonByIdQuery, SeasonDto>
{
    private readonly ISeasonRepository _repository;

    public GetSeasonByIdQueryHandler(ISeasonRepository repository)
    {
        _repository = repository;
    }

    public async Task<SeasonDto> Handle(
        GetSeasonByIdQuery request,
        CancellationToken cancellationToken)
    {
        var season = await _repository.GetByIdAsync(request.Id);

        if (season is null)
            throw new Exception("Season not found.");

        return new SeasonDto
        {
            Id = season.Id,
            Number = season.Number,
            ContentId = season.ContentId
        };
    }
}