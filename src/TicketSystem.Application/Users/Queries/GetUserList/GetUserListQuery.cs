using TicketSystem.Application.Common.Models;
using TicketSystem.Application.Users.Dtos;

namespace TicketSystem.Application.Users.Queries.GetUserList;

public class GetUserListQuery : IRequest<PagedList<UserListDto>>
{
    public int PageIndex { get; set; } = 1;

    public int PageSize { get; set; } = 20;

    public string? SearchKey { get; set; }

    public long? RoleId { get; set; }
}
