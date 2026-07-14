using MediatR;
using Streamfy.Application.Features.Content.DTOs;

namespace Streamfy.Application.Features.Content.Queries.GetAllContent;

public class GetAllContentQuery : IRequest<List<ContentDto>>
{
}