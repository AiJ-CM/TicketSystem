using static BCrypt.Net.BCrypt;

namespace TicketSystem.Application.Auth.Commands.Register;

public class RegisterCommandHandler(ITicketingDbContext db, TimeProvider timeProvider) : IRequestHandler<RegisterCommand, long>
{
    public async Task<long> Handle(
        RegisterCommand request, CancellationToken ct)
    {
        if (await db.Users.AnyAsync(u => string.Equals(u.UserName, request.Username, StringComparison.OrdinalIgnoreCase), ct))
        {
            throw new BusinessException(ExceptionMessages.UsernameAlreadyExists, ErrorCodeEnum.UserCodeDuplicate);
        }

        if (await db.Users.AnyAsync(u => string.Equals(u.Email, request.Email, StringComparison.OrdinalIgnoreCase), ct))
        {
            throw new BusinessException(ExceptionMessages.EmailAlreadyRegistered, ErrorCodeEnum.EmailDuplicate);
        }

        var userRole = await db.Roles.FirstOrDefaultAsync(role => role.RoleName == UserRole.User.ToString(), ct)
            ?? throw new InvalidOperationException(string.Format(ExceptionMessages.UserRoleNotConfiguredFormat, UserRole.User));

        var user = new User
        {
            UserName = request.Username,
            PasswordHash = HashPassword(request.Password),
            Email = request.Email,
            IsActive = true,
            CreatedAt = timeProvider.GetUtcNow().UtcDateTime,
            CreatedBy = request.Username,
        };
        user.Roles.Add(userRole);

        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        return user.Id;
    }
}