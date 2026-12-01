using Microsoft.EntityFrameworkCore;
using TicketSystem.Application.Auth.Commands.BootstrapAdmin;
using TicketSystem.Application.Common.Exceptions;
using TicketSystem.Application.Common.Interfaces;
using TicketSystem.Domain.Entities;
using TicketSystem.Domain.Enums;
using static BCrypt.Net.BCrypt;

namespace TicketSystem.Application.UnitTests.Auth.Commands.BootstrapAdmin;

public class BootstrapAdminCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_Create_Admin_With_Hashed_Password_And_Admin_Role()
    {
        var users = new List<User>();
        var adminRole = new Role { Id = 1, RoleName = UserRole.Admin.ToString() };
        var db = new Mock<ITicketingDbContext>();
        db.Setup(context => context.Users).ReturnsDbSet(users);
        db.Setup(context => context.Roles).ReturnsDbSet([adminRole]);
        db.Setup(context => context.Users.Add(It.IsAny<User>()))
            .Callback<User>(user =>
            {
                user.Id = 42;
                users.Add(user);
            });
        db.Setup(context => context.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var handler = new BootstrapAdminCommandHandler(db.Object, TimeProvider.System);

        var userId = await handler.Handle(
            new BootstrapAdminCommand("admin", "Password9", "admin@example.com"),
            CancellationToken.None);

        userId.Should().Be(42);
        users.Should().ContainSingle();
        users[0].Role.Should().Be(UserRole.Admin);
        users[0].Roles.Should().ContainSingle().Which.Should().BeSameAs(adminRole);
        Verify("Password9", users[0].PasswordHash).Should().BeTrue();
        db.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Reject_When_Admin_Already_Exists()
    {
        var adminRole = new Role { Id = 1, RoleName = UserRole.Admin.ToString() };
        var users = new List<User>
        {
            new() { Id = 10, UserName = "existing-admin", Roles = [adminRole] }
        };
        var db = new Mock<ITicketingDbContext>();
        db.Setup(context => context.Users).ReturnsDbSet(users);
        db.Setup(context => context.Roles).ReturnsDbSet([adminRole]);
        var handler = new BootstrapAdminCommandHandler(db.Object, TimeProvider.System);

        var act = () => handler.Handle(
            new BootstrapAdminCommand("admin", "Password9", "admin@example.com"),
            CancellationToken.None);

        var exception = await act.Should().ThrowAsync<BusinessException>();
        exception.Which.ErrorCode.Should().Be(ErrorCodeEnum.AdminAlreadyExists.ToString());
        db.Verify(context => context.Users.Add(It.IsAny<User>()), Times.Never);
        db.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Translate_Concurrent_Admin_Insert_To_Conflict()
    {
        var adminRole = new Role { Id = 1, RoleName = UserRole.Admin.ToString() };
        var users = new List<User>();
        var db = new Mock<ITicketingDbContext>();
        db.Setup(context => context.Users).ReturnsDbSet(users);
        db.Setup(context => context.Roles).ReturnsDbSet([adminRole]);
        db.Setup(context => context.Users.Add(It.IsAny<User>()));
        db.Setup(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Callback(() => users.Add(new User { Id = 11, UserName = "other-admin", Roles = [adminRole] }))
            .ThrowsAsync(new DbUpdateException("Unique Admin role index violation"));
        var handler = new BootstrapAdminCommandHandler(db.Object, TimeProvider.System);

        var act = () => handler.Handle(
            new BootstrapAdminCommand("admin", "Password9", "admin@example.com"),
            CancellationToken.None);

        var exception = await act.Should().ThrowAsync<BusinessException>();
        exception.Which.ErrorCode.Should().Be(ErrorCodeEnum.AdminAlreadyExists.ToString());
    }
}
