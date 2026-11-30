namespace TicketSystem.Application.Users.Commands.UpdateUserPermissions;

public class UpdateUserPermissionsCommandHandler(ITicketingDbContext db)
    : IRequestHandler<UpdateUserPermissionsCommand>
{
    public async Task Handle(UpdateUserPermissionsCommand request, CancellationToken cancellationToken)
    {
        var user = await db.Users
            .Include(existingUser => existingUser.Roles)
            .FirstOrDefaultAsync(existingUser => existingUser.Id == request.UserId, cancellationToken)
            ?? throw new BusinessException(ExceptionMessages.UserNotFound, ErrorCodeEnum.UserNotFound);

        var roleIds = request.RoleIds.Distinct().ToArray();
        var roles = await db.Roles
            .Where(role => !role.IsDeleted && roleIds.Contains(role.Id))
            .ToListAsync(cancellationToken);

        if (roles.Count != roleIds.Length)
        {
            throw new BusinessException(ExceptionMessages.RequestedRolesNotFound, ErrorCodeEnum.RoleNotFound);
        }

        user.Roles.Clear();
        foreach (var role in roles)
        {
            user.Roles.Add(role);
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
