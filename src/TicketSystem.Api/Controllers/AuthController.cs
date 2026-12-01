using MediatR;
using Microsoft.AspNetCore.Mvc;
using TicketSystem.Application.Auth.Commands.BootstrapAdmin;
using TicketSystem.Application.Auth.Commands.Register;
using TicketSystem.Application.Auth.Dtos;
using TicketSystem.Application.Auth.Queries.GetUser;
using TicketSystem.Application.Auth.Queries.Login;
using TicketSystem.Application.Common.Models;

namespace TicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("bootstrap-admin")]
    public async Task<ActionResult<ApiResult<long>>> BootstrapAdmin(BootstrapAdminCommand request, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(request, cancellationToken);
        return CreatedAtAction(
            actionName: nameof(GetProfile),
            routeValues: null,
            value: ApiResult<long>.Success(id, "管理员账号创建成功")
        );
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResult<long>>> Register(RegisterCommand request, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(request, cancellationToken);
        return CreatedAtAction(
            actionName: nameof(GetProfile),
            routeValues: null,
            value: ApiResult<long>.Success(id)
        );
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResult<LoginResult>>> Login(LoginQuery request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken);
        return ApiResult<LoginResult>.Success(result);
    }

    [HttpGet("profile")]
    [Authorize]
    public async Task<ActionResult<ApiResult<UserProfileDto>>> GetProfile(CancellationToken cancellationToken)
    {
        var user = await mediator.Send(new GetUserProfileQuery(), cancellationToken);

        return ApiResult<UserProfileDto>.Success(user);
    }
}