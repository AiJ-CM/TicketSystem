using TicketSystem.Application.Auth.Dtos;
using TicketSystem.Application.Auth.Mappers;

namespace TicketSystem.Application.Auth.Queries.GetUser;

public class GetUserProfileQueryHandler(ITicketingDbContext context, ICurrentUser currentUser) : IRequestHandler<GetUserProfileQuery, UserProfileDto>
{
    public async Task<UserProfileDto> Handle(GetUserProfileQuery request, CancellationToken ct)
    {
        var user = await context.Users
            .Include(u => u.Roles)
            .ThenInclude(role => role.Permissions)
            .FirstOrDefaultAsync(u => u.Id == currentUser.UserId, ct);

        return user is null
            ? throw new BusinessException(
                string.Format(ExceptionMessages.UserProfileNotFoundFormat, currentUser.UserId),
                errorCode: ErrorCodeEnum.UserNotFound
            )
            : UserProfileMapper.ToProfileDto(user);
    }
}