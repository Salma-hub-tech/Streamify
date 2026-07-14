using MediatR;
using Streamfy.Application.Common.Interfaces;

namespace Streamfy.Application.Features.Seasons.Commands.DeleteSeason;

public class DeleteSeasonCommandHandler : IRequestHandler<DeleteSeasonCommand>
{
    private readonly ISeasonRepository _repository;

    public DeleteSeasonCommandHandler(ISeasonRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(DeleteSeasonCommand request, CancellationToken cancellationToken)
    {
        var season = await _repository.GetByIdAsync(request.Id);

        if (season is null)
            throw new Exception("Season not found.");

        season.SoftDelete();

        await _repository.UpdateAsync(season);
    }
}