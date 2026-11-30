using TicketSystem.Application.Auth.Queries.GetMyPermissions;
using TicketSystem.Application.Common.Interfaces;

namespace TicketSystem.Application.UnitTests.Auth.Queries.GetMyPermissions;

public class GetMyPermissionsQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_Return_Current_User_Permissions_And_Forward_Cancellation_Token()
    {
        var permissions = new[] { "ticket:read", "ticket:create" };
        var permissionProvider = new Mock<IUserPermissionProvider>();
        permissionProvider
            .Setup(x => x.GetPermissionCodesAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyCollection<string>)permissions);
        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(x => x.UserId).Returns(42);
        var handler = new GetMyPermissionsQueryHandler(permissionProvider.Object, currentUser.Object);
        using var cancellationSource = new CancellationTokenSource();
        var cancellationToken = cancellationSource.Token;

        var result = await handler.Handle(new GetMyPermissionsQuery(), cancellationToken);

        result.Should().Equal("ticket:read", "ticket:create");
        permissionProvider.Verify(
            x => x.GetPermissionCodesAsync(42, cancellationToken),
            Times.Once);
    }
}
