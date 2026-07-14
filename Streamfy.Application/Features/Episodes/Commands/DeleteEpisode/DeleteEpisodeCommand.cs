using MediatR;

namespace Streamfy.Application.Features.Episodes.Commands.DeleteEpisode;

public record DeleteEpisodeCommand(int Id) : IRequest;