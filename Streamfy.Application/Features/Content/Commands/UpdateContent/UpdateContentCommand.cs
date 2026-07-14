using MediatR;
using Streamfy.Domain.Enums;

namespace Streamfy.Application.Features.Content.Commands.UpdateContent;

public class UpdateContentCommand : IRequest<bool>
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string ThumbnailUrl { get; set; } = string.Empty;

    public ContentType Type { get; set; }
}