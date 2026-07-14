using Streamfy.Domain.Enums;

namespace Streamfy.Application.Features.Content.DTOs;

public class ContentDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string ThumbnailUrl { get; set; } = string.Empty;

    public ContentType Type { get; set; }
}