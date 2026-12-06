using TicketSystem.Application.Common.Models;
using TicketSystem.Application.Users.Dtos;
using TicketSystem.Application.Users.Mappers;

namespace TicketSystem.Application.Users.Queries.GetUserList;

public class GetUserListQueryHandler(ITicketingDbContext context)
    : IRequestHandler<GetUserListQuery, PagedList<UserListDto>>
{
    public async Task<PagedList<UserListDto>> Handle(GetUserListQuery request, CancellationToken cancellationToken)
    {
        var query = context.Users
            .Include(user => user.Roles)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.SearchKey))
        {
            var searchKey = request.SearchKey.Trim();
            query = query.Where(user =>
                user.UserName.Contains(searchKey)
                || (user.DisplayName != null && user.DisplayName.Contains(searchKey))
                || user.Email.Contains(searchKey));
        }

        if (request.RoleId.HasValue)
        {
            query = query.Where(user => user.Roles.Any(role => role.Id == request.RoleId.Value));
        }

        var totalItems = await query.CountAsync(cancellationToken);
        var users = await query
            .OrderBy(user => user.Id)
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var items = users.Select(UserListMapper.ToDto).ToList();

        return new PagedList<UserListDto>(items, totalItems, request.PageIndex, request.PageSize);
    }
}
