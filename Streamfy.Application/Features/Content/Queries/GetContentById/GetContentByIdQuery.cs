using MediatR;
using Streamfy.Application.Features.Content.DTOs;

namespace Streamfy.Application.Features.Content.Queries.GetContentById;

public class GetContentByIdQuery : IRequest<ContentDto?>
{
    public int Id { get; set; }

    public GetContentByIdQuery(int id)
    {
        Id = id;
    }
}