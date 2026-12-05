namespace TicketSystem.Application.Tickets.Commands.AssignTicket;

public class AssignTicketCommandHandler(ITicketingDbContext context, ITicketAccessPolicy ticketAccessPolicy) : IRequestHandler<AssignTicketCommand>
{
    public async Task Handle(AssignTicketCommand request, CancellationToken cancellationToken)
    {
        var visibleTickets = await ticketAccessPolicy.ApplyVisibilityAsync(context.Tickets, cancellationToken);
        var ticket = await visibleTickets
            .Include(t => t.Assignee)
            .FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken)
            ?? throw new BusinessException(ExceptionMessages.TicketNotFound, ErrorCodeEnum.TicketNotFound);

        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == request.AssigneeId, cancellationToken)
            ?? throw new BusinessException(ExceptionMessages.UserNotFound, ErrorCodeEnum.UserNotFound);

        if (ticket.AssigneeId == request.AssigneeId)
        {
            throw new BusinessException(ExceptionMessages.TicketAlreadyAssigned, ErrorCodeEnum.TicketAlreadyAssigned);
        }

        ticket.AssigneeId = request.AssigneeId;
        ticket.Status = TicketStatus.InProgress;

        await context.SaveChangesAsync(cancellationToken);
    }
}