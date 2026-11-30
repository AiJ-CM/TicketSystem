namespace TicketSystem.Application.Users.Commands.UpdateUserPermissions;

public record UpdateUserPermissionsCommand(
    long UserId,
    IReadOnlyCollection<long> RoleIds
) : IRequest;
