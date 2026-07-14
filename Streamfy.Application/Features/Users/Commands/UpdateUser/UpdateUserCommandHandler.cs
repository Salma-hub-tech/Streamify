using MediatR;
using Microsoft.AspNetCore.Identity;
using Streamfy.Domain.Entities;

namespace Streamfy.Application.Features.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, bool>
{
    private readonly UserManager<User> _userManager;

    public UpdateUserCommandHandler(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.Id.ToString());

        if (user is null)
            return false;

        user.UpdateDetails(request.FullName, request.Email);

        
        var result = await _userManager.UpdateAsync(user);

        return result.Succeeded;
    }
}