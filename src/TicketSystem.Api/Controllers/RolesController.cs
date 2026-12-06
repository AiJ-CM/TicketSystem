using MediatR;
using Microsoft.AspNetCore.Mvc;
using TicketSystem.Application.Common.Models;
using TicketSystem.Application.Roles.Dtos;
using TicketSystem.Application.Roles.Queries.GetRoleList;

namespace TicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RolesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [RequirePermission("role:read")]
    public async Task<ActionResult<ApiResult<IReadOnlyCollection<RoleListDto>>>> GetRoles(
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRoleListQuery(), cancellationToken);
        return ApiResult<IReadOnlyCollection<RoleListDto>>.Success(result);
    }
}
