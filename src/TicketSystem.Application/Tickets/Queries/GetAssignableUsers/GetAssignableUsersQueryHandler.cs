using TicketSystem.Application.Tickets.Dtos;
using TicketSystem.Application.Tickets.Mappers;

namespace TicketSystem.Application.Tickets.Queries.GetAssignableUsers;

public class GetAssignableUsersQueryHandler(ITicketingDbContext context)
    : IRequestHandler<GetAssignableUsersQuery, IReadOnlyCollection<AssignableUserDto>>
{
    public async Task<IReadOnlyCollection<AssignableUserDto>> Handle(
        GetAssignableUsersQuery request,
        CancellationToken cancellationToken)
    {
        var users = await context.Users
            .Where(user => user.IsActive && !user.IsDeleted && user.Roles.Any(role =>
                !role.IsDeleted && role.Permissions.Any(permission =>
                    !permission.IsDeleted && permission.PermissionCode == "ticket:update")))
            .OrderBy(user => user.UserName)
            .ToListAsync(cancellationToken);

        return users.Select(AssignableUserMapper.ToDto).ToList();
    }
}
