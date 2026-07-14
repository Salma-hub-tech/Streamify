using MediatR;

namespace Streamfy.Application.Features.Seasons.Commands.UpdateSeason;

public class UpdateSeasonCommand : IRequest
{
    public int Id { get; set; }
    public int Number { get; set; }
}