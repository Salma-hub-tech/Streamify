using MediatR;

namespace Streamfy.Application.Features.Content.Commands.DeleteContent;

public class DeleteContentCommand : IRequest<bool>
{
    public int Id { get; set; }

    public DeleteContentCommand(int id)
    {
        Id = id;
    }
}