using MediatR;
using Microsoft.AspNetCore.Mvc;
using TicketSystem.Application.Common.Models;
using TicketSystem.Application.Users.Commands.CreateUser;
using TicketSystem.Application.Users.Commands.UpdateUserPermissions;
using TicketSystem.Application.Users.Dtos;
using TicketSystem.Application.Users.Queries.GetUserDetails;
using TicketSystem.Application.Users.Queries.GetUserList;

namespace TicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController(IMediator mediator) : ControllerBase
{
    [HttpGet("list")]
    [RequirePermission("user:read")]
    public async Task<ActionResult<ApiResult<PagedList<UserListDto>>>> GetUsers(
        [FromQuery] GetUserListQuery query,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(query, cancellationToken);
        return ApiResult<PagedList<UserListDto>>.Success(result);
    }

    [HttpGet("{id:long}")]
    [RequirePermission("user:read")]
    public async Task<ActionResult<ApiResult<UserDetailDto>>> GetUserDetails(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetUserDetailsQuery(id), cancellationToken);
        return ApiResult<UserDetailDto>.Success(result);
    }

    [HttpPost]
    [RequirePermission("user:create")]
    public async Task<ActionResult<ApiResult<long>>> CreateUser(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResult<long>.Success(id));
    }

    [HttpPut("permissions")]
    [RequirePermission("user:update")]
    public async Task<ActionResult<ApiResult>> UpdatePermissions(
        UpdateUserPermissionsCommand command,
        CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);
        return ApiResult.Success();
    }
}
