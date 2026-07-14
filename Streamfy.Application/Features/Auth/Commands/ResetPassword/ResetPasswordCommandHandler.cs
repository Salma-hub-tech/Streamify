using MediatR;
using Microsoft.AspNetCore.Identity;
using Streamfy.Application.Common.Shared;
using Streamfy.Domain.Entities;
using System.Net;

namespace Streamfy.Application.Features.Auth.Commands.ResetPassword;

public class ResetPasswordCommandHandler
    : IRequestHandler<ResetPasswordCommand, ResultGeneric<bool>>
{
    private readonly UserManager<User> _userManager;

    public ResetPasswordCommandHandler(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<ResultGeneric<bool>> Handle(
        ResetPasswordCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            return ResultGeneric<bool>.FailureResponse("User not found.");
        }

        // Decode the token because it was URL encoded before sending it in the email
        var decodedToken = WebUtility.UrlDecode(request.Token);

        var result = await _userManager.ResetPasswordAsync(
            user,
            decodedToken,
            request.NewPassword);

        if (!result.Succeeded)
        {
            return ResultGeneric<bool>.FailureResponse(
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        return ResultGeneric<bool>.SuccessResponse(
            true,
            "Password reset successfully.");
    }
}