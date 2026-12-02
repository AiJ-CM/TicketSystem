using Riok.Mapperly.Abstractions;
using TicketSystem.Application.Tickets.Dtos;

namespace TicketSystem.Application.Tickets.Mappers;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class AssignableUserMapper
{
    public static partial AssignableUserDto ToDto(User user);
}
