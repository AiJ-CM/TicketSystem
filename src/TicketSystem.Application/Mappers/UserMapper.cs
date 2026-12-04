using Riok.Mapperly.Abstractions;

namespace TicketSystem.Application.Mappers;

[Mapper]
public partial class UserMapper
{
    public static string GetName(User user)
    {
        return !string.IsNullOrEmpty(user.DisplayName)
            ? user.DisplayName
            : user.UserName;
    }

    public static string? GetNameOrNull(User? user) => user is null ? null : GetName(user);
}