namespace TicketSystem.Application.Users.Commands.CreateUser;

public record CreateUserCommand(
    string Username,
    string Password,
    string Email,
    IReadOnlyCollection<long> RoleIds
) : IRequest<long>;
