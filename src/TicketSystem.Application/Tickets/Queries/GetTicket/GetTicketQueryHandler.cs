using TicketSystem.Application.Common.Interfaces;
using TicketSystem.Application.Tickets.Dtos;
using TicketSystem.Application.Tickets.Mappers;
using TicketSystem.Domain.Enums;

namespace TicketSystem.Application.Tickets.Queries.GetTicket;

public class GetTicketQueryHandler(ITicketingDbContext context, ICurrentUser currentUser) : IRequestHandler<GetTicketQuery, TicketDto>
{
    public async Task<TicketDto> Handle(GetTicketQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;
        var roleNames = await context.Users
            .Where(user => user.Id == userId && user.IsActive && !user.IsDeleted)
            .SelectMany(user => user.Roles)
            .Where(role => !role.IsDeleted)
            .Select(role => role.RoleName)
            .ToListAsync(cancellationToken);

        IQueryable<Ticket> query = context.Tickets;
        if (!roleNames.Contains(nameof(UserRole.Admin)))
        {
            query = roleNames.Contains(nameof(UserRole.Agent))
                ? query.Where(ticket => ticket.CreatorId == userId || ticket.AssigneeId == userId)
                : query.Where(ticket => ticket.CreatorId == userId);
        }

        var ticket = await query
            .Include(t => t.Assignee)
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

        return ticket is null
            ? throw new BusinessException(string.Format(ExceptionMessages.TicketNotFoundFormat, request.Id), ErrorCodeEnum.TicketNotFound)
            : TicketMapper.ToDtoWithUserInfo(ticket);
    }
}