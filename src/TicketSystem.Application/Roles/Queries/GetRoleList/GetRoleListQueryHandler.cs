using TicketSystem.Application.Roles.Dtos;
using TicketSystem.Application.Roles.Mappers;

namespace TicketSystem.Application.Roles.Queries.GetRoleList;

public class GetRoleListQueryHandler(ITicketingDbContext context)
    : IRequestHandler<GetRoleListQuery, IReadOnlyCollection<RoleListDto>>
{
    public async Task<IReadOnlyCollection<RoleListDto>> Handle(
        GetRoleListQuery request,
        CancellationToken cancellationToken)
    {
        var roles = await context.Roles
            .AsNoTracking()
            .OrderBy(role => role.Id)
            .ToListAsync(cancellationToken);

        return [.. roles.Select(RoleMapper.ToListDto)];
    }
}
