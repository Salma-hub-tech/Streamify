using MediatR;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Domain.Entities;

namespace Streamfy.Application.Features.Seasons.Commands.CreateSeason;

public class CreateSeasonCommandHandler : IRequestHandler<CreateSeasonCommand, int>
{
    private readonly ISeasonRepository _seasonRepository;

    public CreateSeasonCommandHandler(ISeasonRepository seasonRepository)
    {
        _seasonRepository = seasonRepository;
    }

    public async Task<int> Handle(CreateSeasonCommand request, CancellationToken cancellationToken)
    {
        var season = new Season(
            request.Number,
            request.ContentId
        );

        await _seasonRepository.AddAsync(season);

        return season.Id;
    }
}