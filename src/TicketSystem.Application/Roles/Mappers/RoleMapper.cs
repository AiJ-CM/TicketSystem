using Riok.Mapperly.Abstractions;
using TicketSystem.Application.Roles.Dtos;

namespace TicketSystem.Application.Roles.Mappers;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class RoleMapper
{
    public static partial RoleListDto ToListDto(Role role);
}
