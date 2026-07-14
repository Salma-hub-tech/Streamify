using MediatR;
using Streamfy.Application.Features.Content.DTOs;

namespace Streamfy.Application.Features.Content.Queries.SearchContent;

public class SearchContentQuery : IRequest<List<ContentDto>>
{
    public string Keyword { get; set; } = string.Empty;
}