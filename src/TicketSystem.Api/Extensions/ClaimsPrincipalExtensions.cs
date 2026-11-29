using System.Security.Claims;
using TicketSystem.Application.Common.Exceptions;

namespace TicketSystem.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static long GetUserId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(claim) || !long.TryParse(claim, out var userId))
            throw new BusinessException(ExceptionMessages.InvalidUserCredential, ErrorCodeEnum.Unauthorized);

        return userId;
    }

    public static string GetUserName(this ClaimsPrincipal user)
    {
        var claim = user.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrWhiteSpace(claim))
            throw new BusinessException(ExceptionMessages.MissingUsernameClaim, ErrorCodeEnum.Unauthorized);
        return claim;
    }
}