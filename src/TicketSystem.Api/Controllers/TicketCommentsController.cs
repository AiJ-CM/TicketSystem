using MediatR;
using Microsoft.AspNetCore.Mvc;
using TicketSystem.Application.Comments.Commands.CreateComment;
using TicketSystem.Application.Comments.Dtos;
using TicketSystem.Application.Comments.Queries.GetComments;
using TicketSystem.Application.Common.Models;

namespace TicketSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketCommentsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [RequirePermission("comment:create")]
    public async Task<ActionResult<ApiResult<long>>> CreateComment(CreateCommentCommand command, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetComments), new { ticketId = command.TicketId }, ApiResult<long>.Success(id));
    }

    [HttpGet("{ticketId}")]
    [RequirePermission("comment:read")]
    public async Task<ActionResult<ApiResult<IEnumerable<CommentDto>>>> GetComments(long ticketId, CancellationToken cancellationToken)
    {
        var comments = await mediator.Send(new GetCommentsByTicketIdQuery(ticketId), cancellationToken);
        return ApiResult<IEnumerable<CommentDto>>.Success(comments);
    }
}