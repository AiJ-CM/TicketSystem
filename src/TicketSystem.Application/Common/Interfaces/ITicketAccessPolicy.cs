namespace TicketSystem.Application.Common.Interfaces;

public interface ITicketAccessPolicy
{
    Task<IQueryable<Ticket>> ApplyVisibilityAsync(
        IQueryable<Ticket> tickets,
        CancellationToken cancellationToken);
}
