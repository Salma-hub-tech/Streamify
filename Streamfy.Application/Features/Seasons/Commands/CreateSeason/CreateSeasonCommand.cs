using MediatR;

namespace Streamfy.Application.Features.Seasons.Commands.CreateSeason;

public class CreateSeasonCommand : IRequest<int>
{
    public int Number { get; set; }
    public int ContentId { get; set; }
}