using Riok.Mapperly.Abstractions;
using TicketSystem.Application.Users.Dtos;

namespace TicketSystem.Application.Users.Mappers;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class UserDetailMapper
{
    [MapProperty(nameof(User.Roles), nameof(UserDetailDto.Roles), Use = nameof(MapRoles))]
    public static partial UserDetailDto ToDto(User user);

    public static partial UserRoleDto ToDto(Role role);

    private static IReadOnlyCollection<UserRoleDto> MapRoles(ICollection<Role> roles)
    {
        return [.. roles.Select(ToDto)];
    }
}
