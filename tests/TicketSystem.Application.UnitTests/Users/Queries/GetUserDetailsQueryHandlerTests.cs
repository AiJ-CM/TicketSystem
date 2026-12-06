using TicketSystem.Application.Common.Exceptions;
using TicketSystem.Application.Common.Interfaces;
using TicketSystem.Application.Users.Queries.GetUserDetails;
using TicketSystem.Domain.Entities;

namespace TicketSystem.Application.UnitTests.Users.Queries;

public class GetUserDetailsQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_Return_User_Details_With_Role_Information()
    {
        var user = new User
        {
            Id = 17,
            UserName = "alice",
            DisplayName = "Alice",
            Email = "alice@example.com",
            IsActive = true,
            CreatedAt = new DateTime(2026, 1, 2),
            UpdatedAt = new DateTime(2026, 2, 3),
            Roles = [new Role { Id = 4, RoleName = "Agent", Description = "Support agent" }]
        };
        var context = new Mock<ITicketingDbContext>();
        context.Setup(database => database.Users).ReturnsDbSet([user]);
        var handler = new GetUserDetailsQueryHandler(context.Object);

        var result = await handler.Handle(new GetUserDetailsQuery(17), CancellationToken.None);

        result.Id.Should().Be(17);
        result.UserName.Should().Be("alice");
        result.DisplayName.Should().Be("Alice");
        result.Email.Should().Be("alice@example.com");
        result.IsActive.Should().BeTrue();
        result.CreatedAt.Should().Be(new DateTime(2026, 1, 2));
        result.UpdatedAt.Should().Be(new DateTime(2026, 2, 3));
        result.Roles.Should().ContainSingle().Which.Should().BeEquivalentTo(new
        {
            Id = 4L,
            RoleName = "Agent",
            Description = "Support agent"
        });
    }

    [Fact]
    public async Task Handle_Should_Throw_When_User_Does_Not_Exist()
    {
        var context = new Mock<ITicketingDbContext>();
        context.Setup(database => database.Users).ReturnsDbSet([]);
        var handler = new GetUserDetailsQueryHandler(context.Object);

        var act = () => handler.Handle(new GetUserDetailsQuery(17), CancellationToken.None);

        await act.Should().ThrowAsync<BusinessException>();
    }
}
