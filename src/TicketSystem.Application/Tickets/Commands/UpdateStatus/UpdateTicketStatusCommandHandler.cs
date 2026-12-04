using TicketSystem.Application.Common.StateMachine;

namespace TicketSystem.Application.Tickets.Commands.UpdateStatus;

public class UpdateTicketStatusCommandHandler(ITicketingDbContext context, ITicketAccessPolicy ticketAccessPolicy) : IRequestHandler<UpdateTicketStatusCommand>
{
    public async Task Handle(UpdateTicketStatusCommand command, CancellationToken cancellationToken)
    {
        var visibleTickets = await ticketAccessPolicy.ApplyVisibilityAsync(context.Tickets, cancellationToken);
        var ticket = await visibleTickets.FirstOrDefaultAsync(t => t.Id == command.TicketId, cancellationToken)
            ?? throw new BusinessException(ExceptionMessages.TicketNotFound, ErrorCodeEnum.TicketNotFound);

        var oldStatus = ticket.Status;
        var (isAllowed, errorCode, message) = TicketStatusTransition.TryTransition(oldStatus, command.NewStatus);
        if (!isAllowed)
            throw new BusinessException(message, errorCode);

        ticket.Status = command.NewStatus;

        await context.SaveChangesAsync(cancellationToken);
    }
}