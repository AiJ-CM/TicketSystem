using TicketSystem.Application.Audit.Dtos;
using TicketSystem.Application.Audit.Mappers;

namespace TicketSystem.Application.Audit.Queries.GetTicketAudits;

public class GetTicketAuditsQueryHandler(
    ITicketingDbContext context,
    ITicketAccessPolicy ticketAccessPolicy)
    : IRequestHandler<GetTicketAuditsQuery, IEnumerable<AuditDto>>
{
    public async Task<IEnumerable<AuditDto>> Handle(GetTicketAuditsQuery query, CancellationToken ct)
    {
        var visibleTickets = await ticketAccessPolicy.ApplyVisibilityAsync(context.Tickets, ct);
        if (!await visibleTickets.AnyAsync(ticket => ticket.Id == query.TicketId, ct))
            throw new BusinessException(ExceptionMessages.TicketNotFound, ErrorCodeEnum.TicketNotFound);

        var ticketAudits = await context.TicketAudits
            .AsNoTracking()
            .Include(a => a.Ticket)
            .Include(a => a.Operator)
            .Where(a => a.TicketId == query.TicketId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);

        var auditDtos = ticketAudits.Select(AuditMapper.ToAuditDto).ToList();

        return auditDtos;
    }
}