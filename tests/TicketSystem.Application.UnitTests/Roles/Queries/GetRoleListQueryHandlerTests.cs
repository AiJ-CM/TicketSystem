using TicketSystem.Application.Common.Interfaces;
using TicketSystem.Application.Roles.Queries.GetRoleList;
using TicketSystem.Domain.Entities;

namespace TicketSystem.Application.UnitTests.Roles.Queries;

public class GetRoleListQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_Return_Roles_Ordered_By_Id_With_Descriptions()
    {
        var context = new Mock<ITicketingDbContext>();
        context.Setup(database => database.Roles).ReturnsDbSet(
        [
            new Role { Id = 3, RoleName = "User", Description = "Regular user" },
            new Role { Id = 1, RoleName = "Admin", Description = "Administrator" },
            new Role { Id = 2, RoleName = "Agent", Description = "Support agent" }
        ]);
        var handler = new GetRoleListQueryHandler(context.Object);

        var result = await handler.Handle(new GetRoleListQuery(), CancellationToken.None);

        result.Select(role => role.Id).Should().Equal(1, 2, 3);
        result.Select(role => role.RoleName).Should().Equal("Admin", "Agent", "User");
        result.Select(role => role.Description).Should().Equal("Administrator", "Support agent", "Regular user");
    }
}
