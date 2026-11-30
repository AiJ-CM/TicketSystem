using TicketSystem.Application.Common.Interfaces;

namespace TicketSystem.Application.Auth.Queries.GetMyPermissions;

public class GetMyPermissionsQueryHandler(
    IUserPermissionProvider permissionProvider,
    ICurrentUser currentUser)
    : IRequestHandler<GetMyPermissionsQuery, IReadOnlyCollection<string>>
{
    public Task<IReadOnlyCollection<string>> Handle(
        GetMyPermissionsQuery request,
        CancellationToken cancellationToken)
    {
        return permissionProvider.GetPermissionCodesAsync(
            currentUser.UserId,
            cancellationToken);
    }
}
