namespace TicketSystem.Application.Tickets.Dtos;

public class AssignableUserDto
{
    public long Id { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string? DisplayName { get; init; }
}
