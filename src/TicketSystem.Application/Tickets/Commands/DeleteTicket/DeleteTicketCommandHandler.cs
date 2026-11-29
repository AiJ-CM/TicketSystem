namespace TicketSystem.Application.Tickets.Commands.DeleteTicket;

public class DeleteTicketCommandHandler(ITicketingDbContext context) : IRequestHandler<DeleteTicketCommand>
{
    public async Task Handle(DeleteTicketCommand command, CancellationToken ct)
    {
        var ticket = await context.Tickets
            .FirstOrDefaultAsync(t => t.Id == command.TicketId && !t.IsDeleted, ct)
            ?? throw new KeyNotFoundException(ExceptionMessages.TicketNotFoundKey);

        context.Tickets.Remove(ticket);


        await context.SaveChangesAsync(ct);
    }
}