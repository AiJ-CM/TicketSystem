using Riok.Mapperly.Abstractions;
using TicketSystem.Application.Auth.Dtos;
using TicketSystem.Application.Mappers;

namespace TicketSystem.Application.Auth.Mappers;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class UserProfileMapper
{
    [MapProperty(
        nameof(User),
        nameof(UserProfileDto.UserName),
        Use = nameof(@UserMapper.GetName))]
    [MapProperty(nameof(User.Roles), nameof(UserProfileDto.Roles), Use = nameof(MapRoles))]
    [MapProperty(nameof(User.Roles), nameof(UserProfileDto.Permissions), Use = nameof(MapPermissions))]
    public static partial UserProfileDto ToProfileDto(User user);

    private static IReadOnlyCollection<string> MapRoles(ICollection<Role> roles)
    {
        return [.. roles
            .Select(role => role.RoleName)
            .Distinct(StringComparer.OrdinalIgnoreCase)];
    }

    private static IReadOnlyCollection<string> MapPermissions(ICollection<Role> roles)
    {
        return [.. roles
            .SelectMany(role => role.Permissions)
            .Select(permission => permission.PermissionCode)
            .Distinct(StringComparer.OrdinalIgnoreCase)];
    }
}