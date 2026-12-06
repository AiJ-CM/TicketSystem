namespace TicketSystem.Application.Roles.Dtos;

public class RoleListDto
{
    public long Id { get; init; }
    public string RoleName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
