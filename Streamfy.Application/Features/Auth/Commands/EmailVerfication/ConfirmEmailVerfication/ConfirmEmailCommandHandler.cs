using MediatR;
using Microsoft.AspNetCore.Identity;
using Streamfy.Domain.Entities;
using System.Net;

namespace Streamfy.Application.Features.Auth.Commands.ConfirmEmail;

public class ConfirmEmailCommandHandler
    : IRequestHandler<ConfirmEmailCommand>
{
    private readonly UserManager<User> _userManager;

    public ConfirmEmailCommandHandler(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task Handle(
        ConfirmEmailCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            throw new Exception("User not found.");
        }

        if (user.EmailConfirmed)
        {
            throw new Exception("Email is already confirmed.");
        }

        // Decode the token because it was URL encoded before sending
        var token = WebUtility.UrlDecode(request.Token);

        var result = await _userManager.ConfirmEmailAsync(user, token);

        if (!result.Succeeded)
        {
            throw new Exception(string.Join(
                ", ",
                result.Errors.Select(e => e.Description)));
        }
    }
}