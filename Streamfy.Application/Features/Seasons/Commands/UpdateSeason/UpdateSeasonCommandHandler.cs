using MediatR;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Seasons.Commands.UpdateSeason;

public class UpdateSeasonCommandHandler
    : IRequestHandler<UpdateSeasonCommand>
{
    private readonly ISeasonRepository _repository;

    public UpdateSeasonCommandHandler(ISeasonRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(UpdateSeasonCommand request, CancellationToken cancellationToken)
    {
        var season = await _repository.GetByIdAsync(request.Id);

        if (season is null)
            throw new Exception("Season not found.");

        season.Update(request.Number);

        await _repository.UpdateAsync(season);
    }
}