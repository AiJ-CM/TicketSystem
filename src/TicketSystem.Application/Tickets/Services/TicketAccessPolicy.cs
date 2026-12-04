namespace TicketSystem.Application.Tickets.Services;

public sealed class TicketAccessPolicy(ITicketingDbContext context, ICurrentUser currentUser) : ITicketAccessPolicy
{
    public async Task<IQueryable<Ticket>> ApplyVisibilityAsync(
        IQueryable<Ticket> tickets,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;
        var roleNames = await context.Users
            .Where(user => user.Id == userId && user.IsActive)
            .SelectMany(user => user.Roles)
            .Select(role => role.RoleName)
            .ToListAsync(cancellationToken);

        if (roleNames.Contains(nameof(UserRole.Admin)))
            return tickets;

        if (roleNames.Contains(nameof(UserRole.Agent)))
            return tickets.Where(ticket => ticket.CreatorId == userId || ticket.AssigneeId == userId);

        if (roleNames.Contains(nameof(UserRole.User)))
            return tickets.Where(ticket => ticket.CreatorId == userId);

        return tickets.Where(_ => false);
    }
}
