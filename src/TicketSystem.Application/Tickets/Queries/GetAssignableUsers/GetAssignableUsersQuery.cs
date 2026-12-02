using TicketSystem.Application.Tickets.Dtos;

namespace TicketSystem.Application.Tickets.Queries.GetAssignableUsers;

public record GetAssignableUsersQuery : IRequest<IReadOnlyCollection<AssignableUserDto>>;
