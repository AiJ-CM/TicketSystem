using TicketSystem.Application.Common.Interfaces;
using TicketSystem.Application.Tickets.Dtos;
using TicketSystem.Application.Tickets.Mappers;

namespace TicketSystem.Application.Tickets.Queries.GetTicket;

public class GetTicketQueryHandler(ITicketingDbContext context, ITicketAccessPolicy ticketAccessPolicy) : IRequestHandler<GetTicketQuery, TicketDto>
{
    public async Task<TicketDto> Handle(GetTicketQuery request, CancellationToken cancellationToken)
    {
        var query = await ticketAccessPolicy.ApplyVisibilityAsync(context.Tickets, cancellationToken);
        var ticket = await query
            .Include(t => t.Assignee)
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

        return ticket is null
            ? throw new BusinessException(string.Format(ExceptionMessages.TicketNotFoundFormat, request.Id), ErrorCodeEnum.TicketNotFound)
            : TicketMapper.ToDtoWithUserInfo(ticket);
    }
}