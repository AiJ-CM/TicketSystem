using TicketSystem.Application.Common.Interfaces;
using TicketSystem.Application.Tickets.Queries.GetAssignableUsers;
using TicketSystem.Domain.Entities;

namespace TicketSystem.Application.UnitTests.Tickets.Queries;

public class GetAssignableUsersQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_Return_Active_Users_With_TicketUpdate_Permission_Ordered_By_Username()
    {
        var updatePermission = new Permission { PermissionCode = "ticket:update" };
        var readPermission = new Permission { PermissionCode = "ticket:read" };
        var updateRole = new Role { Permissions = [updatePermission] };
        var readRole = new Role { Permissions = [readPermission] };
        var qualifiedUser = new User
        {
            Id = 2,
            UserName = "zara",
            DisplayName = "Zara",
            Roles = [updateRole]
        };
        var firstUser = new User
        {
            Id = 1,
            UserName = "alice",
            DisplayName = "Alice",
            Roles = [updateRole]
        };
        var users = new[]
        {
            qualifiedUser,
            firstUser,
            new User { Id = 3, UserName = "reader", Roles = [readRole] },
            new User { Id = 4, UserName = "inactive", IsActive = false, Roles = [updateRole] },
            new User { Id = 5, UserName = "deleted", IsDeleted = true, Roles = [updateRole] },
            new User
            {
                Id = 6,
                UserName = "deleted-role",
                Roles = [new Role { IsDeleted = true, Permissions = [updatePermission] }]
            },
            new User
            {
                Id = 7,
                UserName = "deleted-permission",
                Roles = [new Role { Permissions = [new Permission { IsDeleted = true, PermissionCode = "ticket:update" }] }]
            }
        };
        var db = new Mock<ITicketingDbContext>();
        db.Setup(context => context.Users).ReturnsDbSet(users);
        var handler = new GetAssignableUsersQueryHandler(db.Object);

        var result = await handler.Handle(new GetAssignableUsersQuery(), CancellationToken.None);

        result.Should().HaveCount(2);
        result.Select(user => user.Id).Should().Equal(1, 2);
        result.Select(user => user.UserName).Should().Equal("alice", "zara");
        result.First().DisplayName.Should().Be("Alice");
    }
}
