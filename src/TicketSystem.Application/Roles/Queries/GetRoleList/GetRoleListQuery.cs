using TicketSystem.Application.Roles.Dtos;

namespace TicketSystem.Application.Roles.Queries.GetRoleList;

public record GetRoleListQuery : IRequest<IReadOnlyCollection<RoleListDto>>;
