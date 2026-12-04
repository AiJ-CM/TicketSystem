namespace TicketSystem.Application.Tickets.Commands.DeleteTicket;

public class DeleteTicketCommandHandler(ITicketingDbContext context, ITicketAccessPolicy ticketAccessPolicy) : IRequestHandler<DeleteTicketCommand>
{
    public async Task Handle(DeleteTicketCommand command, CancellationToken ct)
    {
        var visibleTickets = await ticketAccessPolicy.ApplyVisibilityAsync(context.Tickets, ct);
        var ticket = await visibleTickets
            .FirstOrDefaultAsync(t => t.Id == command.TicketId, ct)
            ?? throw new KeyNotFoundException(ExceptionMessages.TicketNotFoundKey);

        context.Tickets.Remove(ticket);


        await context.SaveChangesAsync(ct);
    }
}