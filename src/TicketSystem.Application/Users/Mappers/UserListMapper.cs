using Riok.Mapperly.Abstractions;
using TicketSystem.Application.Users.Dtos;

namespace TicketSystem.Application.Users.Mappers;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class UserListMapper
{
    [MapProperty(nameof(User.Roles), nameof(UserListDto.Roles), Use = nameof(MapRoles))]
    public static partial UserListDto ToDto(User user);

    private static IReadOnlyCollection<string> MapRoles(ICollection<Role> roles)
    {
        return [.. roles.Select(role => role.RoleName)];
    }
}
