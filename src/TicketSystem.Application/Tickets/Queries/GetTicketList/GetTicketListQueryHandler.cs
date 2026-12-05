using TicketSystem.Application.Common.Models;
using TicketSystem.Application.Tickets.Dtos;
using TicketSystem.Application.Tickets.Mappers;

namespace TicketSystem.Application.Tickets.Queries.GetTicketList;

public class GetTicketListQueryHandler(ITicketingDbContext context, ITicketAccessPolicy ticketAccessPolicy)
    : IRequestHandler<GetTicketListQuery, PagedList<TicketDto>>
{
    public async Task<PagedList<TicketDto>> Handle(GetTicketListQuery request, CancellationToken cancellationToken)
    {
        var query = await ticketAccessPolicy.ApplyVisibilityAsync(
            context.Tickets
                .Include(t => t.Creator)
                .Include(t => t.Assignee)
                .AsNoTracking(),
            cancellationToken);

        if (request.Status.HasValue)
        {
            query = query.Where(t => t.Status == request.Status.Value);
        }
        if (request.Priority.HasValue)
        {
            query = query.Where(t => t.Priority == request.Priority.Value);
        }
        if (request.AssignedTo.HasValue)
        {
            query = query.Where(t => t.AssigneeId == request.AssignedTo.Value);
        }
        if (!string.IsNullOrWhiteSpace(request.SearchKey))
        {
            var searchKey = request.SearchKey.Trim();
            query = query.Where(t =>
                t.CreatedBy.Contains(searchKey)
                || t.Title.Contains(searchKey)
                || t.Description.Contains(searchKey));
        }

        var totalItems = await query.CountAsync(cancellationToken);

        var tickets = await query
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var items = tickets.Select(TicketMapper.ToDtoWithUserInfo).ToList();

        return new PagedList<TicketDto>(items, totalItems, request.PageIndex, request.PageSize);
    }
}