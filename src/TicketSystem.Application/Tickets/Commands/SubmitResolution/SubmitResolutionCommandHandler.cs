using TicketSystem.Application.Common.StateMachine;

namespace TicketSystem.Application.Tickets.Commands.SubmitResolution;

public class SubmitResolutionCommandHandler(ITicketingDbContext context, ITicketAccessPolicy ticketAccessPolicy) : IRequestHandler<SubmitResolutionCommand>
{
    public async Task Handle(SubmitResolutionCommand command, CancellationToken ct)
    {
        var visibleTickets = await ticketAccessPolicy.ApplyVisibilityAsync(context.Tickets, ct);
        var ticket = await visibleTickets
            .FirstOrDefaultAsync(t => t.Id == command.TicketId, ct)
            ?? throw new KeyNotFoundException(ExceptionMessages.TicketNotFoundKey);

        var oldStatus = ticket.Status;
        var newStatus = TicketStatus.Resolved;
        var (isAllowed, errorCode, message) = TicketStatusTransition.TryTransition(oldStatus, newStatus);
        if (!isAllowed)
            throw new BusinessException(message, errorCode);

        ticket.Status = newStatus;

        await context.SaveChangesAsync(ct);
    }
}