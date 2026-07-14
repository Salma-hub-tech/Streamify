using MediatR;
using Streamfy.Domain.Enums;

namespace Streamfy.Application.Features.Content.Commands.CreateContent;

public class CreateContentCommand : IRequest<int>
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string? ThumbnailUrl { get; set; } = string.Empty;

    public ContentType Type { get; set; }
}