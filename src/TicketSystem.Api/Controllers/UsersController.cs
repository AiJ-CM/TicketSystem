using MediatR;
using Microsoft.AspNetCore.Mvc;
using TicketSystem.Application.Common.Models;
using TicketSystem.Application.Users.Commands.CreateUser;
using TicketSystem.Application.Users.Commands.UpdateUserPermissions;

namespace TicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [RequirePermission("user:create")]
    public async Task<ActionResult<ApiResult<long>>> CreateUser(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResult<long>.Success(id));
    }

    [HttpPut("permissions")]
    [RequirePermission("user:update")]
    public async Task<ActionResult<ApiResult<object>>> UpdatePermissions(
        UpdateUserPermissionsCommand command,
        CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);
        return ApiResult<object>.Success(null);
    }
}
