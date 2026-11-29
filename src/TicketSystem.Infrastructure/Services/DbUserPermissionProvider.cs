namespace TicketSystem.Infrastructure.Services;

public class DbUserPermissionProvider(ITicketingDbContext db) : IUserPermissionProvider
{
    public async Task<IReadOnlyCollection<string>> GetPermissionCodesAsync(
        long userId,
        CancellationToken cancellationToken = default)
    {
        var permissionCodes = await db.Users
            .AsNoTracking()
            .Where(user => user.Id == userId && user.IsActive)
            .SelectMany(user => user.Roles)
            .SelectMany(role => role.Permissions)
            .Where(permission => !permission.IsDeleted)
            .Select(permission => permission.PermissionCode)
            .Distinct()
            .ToArrayAsync(cancellationToken);

        return permissionCodes;
    }
}
