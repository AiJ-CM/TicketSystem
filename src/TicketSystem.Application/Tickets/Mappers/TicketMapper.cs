using Riok.Mapperly.Abstractions;
using TicketSystem.Application.Mappers;
using TicketSystem.Application.Tickets.Dtos;

namespace TicketSystem.Application.Tickets.Mappers;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class TicketMapper
{
    [MapProperty(nameof(Ticket.CreatedBy), nameof(TicketDto.CreatorName))]
    [MapProperty(nameof(Ticket.Assignee), nameof(TicketDto.AssigneeName), Use = nameof(@UserMapper.GetNameOrNull))]
    public static partial TicketDto ToDtoWithUserInfo(Ticket ticket);
}