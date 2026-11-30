using static BCrypt.Net.BCrypt;

namespace TicketSystem.Application.Users.Commands.CreateUser;

public class CreateUserCommandHandler(ITicketingDbContext db, TimeProvider timeProvider)
    : IRequestHandler<CreateUserCommand, long>
{
    public async Task<long> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        if (await db.Users.AnyAsync(user => string.Equals(user.UserName, request.Username, StringComparison.OrdinalIgnoreCase), cancellationToken))
        {
            throw new BusinessException(ExceptionMessages.UsernameAlreadyExists, ErrorCodeEnum.UserCodeDuplicate);
        }

        if (await db.Users.AnyAsync(user => string.Equals(user.Email, request.Email, StringComparison.OrdinalIgnoreCase), cancellationToken))
        {
            throw new BusinessException(ExceptionMessages.EmailAlreadyRegistered, ErrorCodeEnum.EmailDuplicate);
        }

        var roleIds = request.RoleIds.Distinct().ToArray();
        var roles = await db.Roles
            .Where(role => !role.IsDeleted && roleIds.Contains(role.Id))
            .ToListAsync(cancellationToken);

        if (roles.Count != roleIds.Length)
        {
            throw new BusinessException(ExceptionMessages.RequestedRolesNotFound, ErrorCodeEnum.RoleNotFound);
        }

        var user = new User
        {
            UserName = request.Username,
            PasswordHash = HashPassword(request.Password),
            Email = request.Email,
            IsActive = true,
            CreatedAt = timeProvider.GetUtcNow().UtcDateTime,
            CreatedBy = request.Username
        };

        foreach (var role in roles)
        {
            user.Roles.Add(role);
        }

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
