namespace TicketSystem.Application.Users.Dtos;

public class UserDetailDto
{
    public long Id { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string? DisplayName { get; init; }
    public string Email { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public IReadOnlyCollection<UserRoleDto> Roles { get; init; } = [];
}

public class UserRoleDto
{
    public long Id { get; init; }
    public string RoleName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
