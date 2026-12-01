namespace TicketSystem.Application.Auth.Commands.BootstrapAdmin;

public record BootstrapAdminCommand(
    string Username,
    string Password,
    string Email
) : IRequest<long>;
