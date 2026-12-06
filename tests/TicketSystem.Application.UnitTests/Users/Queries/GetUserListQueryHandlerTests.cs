using TicketSystem.Application.Common.Interfaces;
using TicketSystem.Application.Users.Queries.GetUserList;
using TicketSystem.Domain.Entities;

namespace TicketSystem.Application.UnitTests.Users.Queries;

public class GetUserListQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_Search_Filter_By_Role_And_Return_Paged_Results()
    {
        var users = new[]
        {
            new User
            {
                Id = 1,
                UserName = "match-user",
                DisplayName = "First",
                Email = "first@example.com",
                Roles = [new Role { Id = 7, RoleName = "Admin" }]
            },
            new User
            {
                Id = 2,
                UserName = "second",
                DisplayName = "match display",
                Email = "second@example.com",
                Roles = [new Role { Id = 7, RoleName = "Admin" }]
            },
            new User
            {
                Id = 3,
                UserName = "third",
                DisplayName = "Third",
                Email = "match@example.com",
                Roles = [new Role { Id = 8, RoleName = "Agent" }]
            },
            new User
            {
                Id = 4,
                UserName = "other",
                DisplayName = "Other",
                Email = "other@example.com",
                Roles = [new Role { Id = 7, RoleName = "Admin" }]
            }
        };
        var context = new Mock<ITicketingDbContext>();
        context.Setup(database => database.Users).ReturnsDbSet(users);
        var handler = new GetUserListQueryHandler(context.Object);

        var searchResult = await handler.Handle(
            new GetUserListQuery { SearchKey = " match " },
            CancellationToken.None);
        var filteredPage = await handler.Handle(
            new GetUserListQuery { SearchKey = "match", RoleId = 7, PageIndex = 2, PageSize = 1 },
            CancellationToken.None);

        searchResult.TotalItems.Should().Be(3);
        searchResult.Items.Select(user => user.Id).Should().Equal(1, 2, 3);
        filteredPage.TotalItems.Should().Be(2);
        filteredPage.TotalPages.Should().Be(2);
        filteredPage.Items.Should().ContainSingle();
        filteredPage.Items[0].Id.Should().Be(2);
        filteredPage.Items[0].Roles.Should().ContainSingle().Which.Should().Be("Admin");
    }
}
