namespace TicketSystem.Application.Users.Dtos;

public class UserListDto
{
    public long Id { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string? DisplayName { get; init; }
    public string Email { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public IReadOnlyCollection<string> Roles { get; init; } = [];
}
