using MediatR;
using Microsoft.AspNetCore.Mvc;
using TicketSystem.Application.Audit.Dtos;
using TicketSystem.Application.Audit.Queries.GetTicketAudits;
using TicketSystem.Application.Common.Models;
using TicketSystem.Application.Tickets.Commands.AssignTicket;
using TicketSystem.Application.Tickets.Commands.CloseTicket;
using TicketSystem.Application.Tickets.Commands.CreateTicket;
using TicketSystem.Application.Tickets.Commands.DeleteTicket;
using TicketSystem.Application.Tickets.Commands.SubmitResolution;
using TicketSystem.Application.Tickets.Commands.UpdateStatus;
using TicketSystem.Application.Tickets.Dtos;
using TicketSystem.Application.Tickets.Queries.GetAssignableUsers;
using TicketSystem.Application.Tickets.Queries.GetTicket;
using TicketSystem.Application.Tickets.Queries.GetTicketList;

namespace TicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketsController(IMediator mediator) : ControllerBase
{
    [HttpPost("createTicket")]
    [RequirePermission("ticket:create")]
    public async Task<ActionResult<ApiResult<long>>> CreateTicket(CreateTicketCommand command, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetTicket), new { id }, ApiResult<long>.Success(id));
    }

    [HttpGet("{id}")]
    [RequirePermission("ticket:read")]
    public async Task<ActionResult<ApiResult<TicketDto>>> GetTicket(long id, CancellationToken cancellationToken)
    {
        var query = new GetTicketQuery(id);
        var ticketDto = await mediator.Send(query, cancellationToken);
        return ApiResult<TicketDto>.Success(ticketDto);
    }

    [HttpGet("assignable-users")]
    [RequirePermission("ticket:assign")]
    public async Task<ActionResult<ApiResult<IReadOnlyCollection<AssignableUserDto>>>> GetAssignableUsers(
        CancellationToken cancellationToken)
    {
        var users = await mediator.Send(new GetAssignableUsersQuery(), cancellationToken);
        return ApiResult<IReadOnlyCollection<AssignableUserDto>>.Success(users);
    }

    [HttpPost("assign")]
    [RequirePermission("ticket:assign")]
    public async Task<ActionResult<ApiResult<object>>> Assign(AssignTicketCommand command, CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);
        return ApiResult<object>.Success(null);
    }

    [HttpPost("updateStatus")]
    [RequirePermission("ticket:update")]
    public async Task<ActionResult<ApiResult<object>>> UpdateStatus(UpdateTicketStatusCommand command, CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);
        return ApiResult<object>.Success(null);
    }

    [HttpPost("list")]
    [RequirePermission("ticket:read")]
    public async Task<ActionResult<ApiResult<PagedList<TicketDto>>>> GetTickets(GetTicketListQuery query, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(query, cancellationToken);
        return ApiResult<PagedList<TicketDto>>.Success(result);
    }

    [HttpPost("submitResolution")]
    [RequirePermission("ticket:resolve")]
    public async Task<ActionResult<ApiResult<object>>> SubmitResolution(SubmitResolutionCommand command, CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);
        return ApiResult<object>.Success(null);
    }

    [HttpPost("close")]
    [RequirePermission("ticket:update")]
    public async Task<ActionResult<ApiResult<object>>> Close(CloseTicketCommand command, CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);
        return ApiResult<object>.Success(null);
    }

    [HttpDelete("{id}")]
    [RequirePermission("ticket:delete")]
    public async Task<ActionResult<ApiResult<object>>> Delete(long id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteTicketCommand(id), cancellationToken);
        return ApiResult<object>.Success(null);
    }

    [HttpGet("audits/{id}")]
    [RequirePermission("ticket:audit")]
    public async Task<ActionResult<ApiResult<IEnumerable<AuditDto>>>> GetAudits(long id, CancellationToken cancellationToken)
    {
        var audits = await mediator.Send(new GetTicketAuditsQuery(id), cancellationToken);
        return ApiResult<IEnumerable<AuditDto>>.Success(audits);
    }
}