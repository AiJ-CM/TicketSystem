using TicketSystem.Application.Comments.Dtos;
using TicketSystem.Application.Comments.Mappers;

namespace TicketSystem.Application.Comments.Queries.GetComments;

public class GetCommentsByTicketIdQueryHandler(
    ITicketingDbContext context,
    ITicketAccessPolicy ticketAccessPolicy) : IRequestHandler<GetCommentsByTicketIdQuery, IEnumerable<CommentDto>>
{
    public async Task<IEnumerable<CommentDto>> Handle(GetCommentsByTicketIdQuery query, CancellationToken ct)
    {
        var visibleTickets = await ticketAccessPolicy.ApplyVisibilityAsync(context.Tickets, ct);
        if (!await visibleTickets.AnyAsync(ticket => ticket.Id == query.TicketId, ct))
            throw new BusinessException(ExceptionMessages.TicketNotFound, ErrorCodeEnum.TicketNotFound);

        var comments = await context.TicketComments
            .AsNoTracking()
            .Include(c => c.Commenter)
            .Where(c => c.TicketId == query.TicketId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(ct);


        return comments.Select(c => CommentMapper.ToDto(c));
    }
}