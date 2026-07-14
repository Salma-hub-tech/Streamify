using MediatR;

namespace Streamfy.Application.Features.Seasons.Commands.DeleteSeason;

public record DeleteSeasonCommand(int Id) : IRequest;