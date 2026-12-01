using TicketSystem.Application.Auth.Queries.GetUser;
using TicketSystem.Application.Common.Interfaces;
using TicketSystem.Domain.Entities;

namespace TicketSystem.Application.UnitTests.Auth.Queries.GetUser;

public class GetUserProfileQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_Return_Current_User_Profile_With_Roles_And_Active_Permissions()
    {
        var user = new User
        {
            Id = 42,
            UserName = "alice",
            DisplayName = "Alice",
            Email = "alice@example.com",
            Roles =
            [
                new Role
                {
                    RoleName = "Agent",
                    Permissions =
                    [
                        new Permission { PermissionCode = "ticket:read" },
                        new Permission { PermissionCode = "ticket:create" },
                        new Permission { PermissionCode = "ticket:deleted", IsDeleted = true }
                    ]
                },
                new Role
                {
                    RoleName = "agent",
                    Permissions = [new Permission { PermissionCode = "ticket:read" }]
                },
                new Role
                {
                    RoleName = "DeletedRole",
                    IsDeleted = true,
                    Permissions = [new Permission { PermissionCode = "ticket:delete" }]
                }
            ]
        };
        var db = new Mock<ITicketingDbContext>();
        db.Setup(x => x.Users).ReturnsDbSet([user]);
        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(x => x.UserId).Returns(42);
        var handler = new GetUserProfileQueryHandler(db.Object, currentUser.Object);

        var result = await handler.Handle(new GetUserProfileQuery(), CancellationToken.None);

        result.Id.Should().Be(42);
        result.UserName.Should().Be("Alice");
        result.Email.Should().Be("alice@example.com");
        result.Roles.Should().Equal("Agent");
        result.Permissions.Should().Equal("ticket:read", "ticket:create");
    }
}
