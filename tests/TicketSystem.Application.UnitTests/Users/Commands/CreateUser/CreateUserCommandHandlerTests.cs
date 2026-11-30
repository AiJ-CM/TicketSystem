using TicketSystem.Application.Common.Exceptions;
using TicketSystem.Application.Common.Interfaces;
using TicketSystem.Application.Users.Commands.CreateUser;
using TicketSystem.Domain.Entities;
using static BCrypt.Net.BCrypt;

namespace TicketSystem.Application.UnitTests.Users.Commands.CreateUser;

public class CreateUserCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_Create_User_With_Hashed_Password_And_Assign_Requested_Roles()
    {
        var roles = new[]
        {
            new Role { Id = 2, RoleName = "Agent" },
            new Role { Id = 3, RoleName = "User" }
        };
        User? createdUser = null;
        var db = CreateDb(roles);
        db.Setup(context => context.Users.Add(It.IsAny<User>()))
            .Callback<User>(user =>
            {
                user.Id = 55;
                createdUser = user;
            });
        var handler = new CreateUserCommandHandler(db.Object, TimeProvider.System);

        var id = await handler.Handle(
            new CreateUserCommand("alice_1", "Password9", "alice@example.com", [2, 3]),
            CancellationToken.None);

        id.Should().Be(55);
        createdUser.Should().NotBeNull();
        createdUser!.UserName.Should().Be("alice_1");
        createdUser.Email.Should().Be("alice@example.com");
        createdUser.IsActive.Should().BeTrue();
        createdUser.Roles.Select(role => role.Id).Should().BeEquivalentTo(new long[] { 2, 3 });
        Verify("Password9", createdUser.PasswordHash).Should().BeTrue();
        db.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Reject_Duplicate_Username_Without_Persisting()
    {
        var existingUser = new User { Id = 1, UserName = "alice", Email = "other@example.com" };
        var db = CreateDb([], existingUser);
        var handler = new CreateUserCommandHandler(db.Object, TimeProvider.System);

        var act = () => handler.Handle(
            new CreateUserCommand("alice", "Password9", "alice@example.com", [2]),
            CancellationToken.None);

        var exception = await act.Should().ThrowAsync<BusinessException>();
        exception.Which.ErrorCode.Should().Be(ErrorCodeEnum.UserCodeDuplicate.ToString());
        db.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Reject_Duplicate_Email_Without_Persisting()
    {
        var existingUser = new User { Id = 1, UserName = "other", Email = "alice@example.com" };
        var db = CreateDb([], existingUser);
        var handler = new CreateUserCommandHandler(db.Object, TimeProvider.System);

        var act = () => handler.Handle(
            new CreateUserCommand("alice", "Password9", "alice@example.com", [2]),
            CancellationToken.None);

        var exception = await act.Should().ThrowAsync<BusinessException>();
        exception.Which.ErrorCode.Should().Be(ErrorCodeEnum.EmailDuplicate.ToString());
        db.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Reject_Unknown_Role_Without_Persisting()
    {
        var db = CreateDb([]);
        var handler = new CreateUserCommandHandler(db.Object, TimeProvider.System);

        var act = () => handler.Handle(
            new CreateUserCommand("alice", "Password9", "alice@example.com", [999]),
            CancellationToken.None);

        var exception = await act.Should().ThrowAsync<BusinessException>();
        exception.Which.ErrorCode.Should().Be(ErrorCodeEnum.RoleNotFound.ToString());
        db.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private static Mock<ITicketingDbContext> CreateDb(Role[] roles, params User[] users)
    {
        var db = new Mock<ITicketingDbContext>();
        db.Setup(context => context.Users).ReturnsDbSet(users);
        db.Setup(context => context.Roles).ReturnsDbSet(roles);
        db.Setup(context => context.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        return db;
    }
}
