using static BCrypt.Net.BCrypt;

namespace TicketSystem.Application.Auth.Commands.BootstrapAdmin;

public class BootstrapAdminCommandHandler(ITicketingDbContext db, TimeProvider timeProvider)
    : IRequestHandler<BootstrapAdminCommand, long>
{
    public async Task<long> Handle(BootstrapAdminCommand request, CancellationToken cancellationToken)
    {
        var adminRole = await db.Roles.FirstOrDefaultAsync(
            role => role.RoleName == UserRole.Admin.ToString() && !role.IsDeleted,
            cancellationToken)
            ?? throw new InvalidOperationException("The Admin role is not configured.");

        if (await HasAdminAsync(adminRole.Id, cancellationToken))
            throw AdminAlreadyExists();

        if (await db.Users.AnyAsync(user => user.UserName == request.Username, cancellationToken))
            throw new BusinessException(ExceptionMessages.UsernameAlreadyExists, ErrorCodeEnum.UserCodeDuplicate);

        if (await db.Users.AnyAsync(user => user.Email == request.Email, cancellationToken))
            throw new BusinessException(ExceptionMessages.EmailAlreadyRegistered, ErrorCodeEnum.EmailDuplicate);

        var user = new User
        {
            UserName = request.Username,
            PasswordHash = HashPassword(request.Password),
            Email = request.Email,
            Role = UserRole.Admin,
            IsActive = true,
            CreatedAt = timeProvider.GetUtcNow().UtcDateTime,
            CreatedBy = request.Username
        };
        user.Roles.Add(adminRole);

        db.Users.Add(user);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            if (await HasAdminAsync(adminRole.Id, cancellationToken))
                throw AdminAlreadyExists();

            throw;
        }

        return user.Id;
    }

    private Task<bool> HasAdminAsync(long adminRoleId, CancellationToken cancellationToken) =>
        db.Users
            .IgnoreQueryFilters()
            .AnyAsync(
                user => user.Roles.Any(role => role.Id == adminRoleId),
                cancellationToken);

    private static BusinessException AdminAlreadyExists() =>
        new("管理员账号已初始化。", ErrorCodeEnum.AdminAlreadyExists);
}
