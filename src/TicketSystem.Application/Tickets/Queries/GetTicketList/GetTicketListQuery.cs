using TicketSystem.Application.Common.Models;
using TicketSystem.Application.Tickets.Dtos;

namespace TicketSystem.Application.Tickets.Queries.GetTicketList;

public class GetTicketListQuery : IRequest<PagedList<TicketDto>>
{
    public int PageIndex { get; set; } = 1;

    public int PageSize { get; set; } = 20;

    public TicketStatus? Status { get; set; }

    public TicketPriority? Priority { get; set; }

    public long? AssignedTo { get; set; }

    public string? SearchKey { get; set; }
}