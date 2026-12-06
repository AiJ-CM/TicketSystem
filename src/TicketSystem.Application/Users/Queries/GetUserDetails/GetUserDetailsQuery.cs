using TicketSystem.Application.Users.Dtos;

namespace TicketSystem.Application.Users.Queries.GetUserDetails;

public record GetUserDetailsQuery(long Id) : IRequest<UserDetailDto>;
