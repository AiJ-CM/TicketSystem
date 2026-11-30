using TicketSystem.Application.Common.Exceptions;
using TicketSystem.Application.Common.Interfaces;
using TicketSystem.Application.Users.Commands.UpdateUserPermissions;
using TicketSystem.Domain.Entities;

namespace TicketSystem.Application.UnitTests.Users.Commands.UpdateUserPermissions;

public class UpdateUserPermissionsCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_Replace_User_Roles_And_Save()
    {
        var existingRole = new Role { Id = 1, RoleName = "User" };
        var requestedRole = new Role { Id = 2, RoleName = "Agent" };
        var user = new User { Id = 7, Roles = [existingRole] };
        var db = new Mock<ITicketingDbContext>();
        db.Setup(context => context.Users).ReturnsDbSet([user]);
        db.Setup(context => context.Roles).ReturnsDbSet([requestedRole]);
        db.Setup(context => context.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var handler = new UpdateUserPermissionsCommandHandler(db.Object);

        await handler.Handle(new UpdateUserPermissionsCommand(user.Id, [requestedRole.Id]), CancellationToken.None);

        user.Roles.Should().ContainSingle().Which.Should().BeSameAs(requestedRole);
        db.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Reject_Missing_User_Without_Saving()
    {
        var db = new Mock<ITicketingDbContext>();
        db.Setup(context => context.Users).ReturnsDbSet(Array.Empty<User>());
        var handler = new UpdateUserPermissionsCommandHandler(db.Object);

        var act = () => handler.Handle(new UpdateUserPermissionsCommand(404, []), CancellationToken.None);

        var exception = await act.Should().ThrowAsync<BusinessException>();
        exception.Which.ErrorCode.Should().Be(ErrorCodeEnum.UserNotFound.ToString());
        db.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Reject_Unknown_Role_Without_Saving()
    {
        var user = new User { Id = 7 };
        var db = new Mock<ITicketingDbContext>();
        db.Setup(context => context.Users).ReturnsDbSet([user]);
        db.Setup(context => context.Roles).ReturnsDbSet(Array.Empty<Role>());
        var handler = new UpdateUserPermissionsCommandHandler(db.Object);

        var act = () => handler.Handle(new UpdateUserPermissionsCommand(user.Id, [999]), CancellationToken.None);

        var exception = await act.Should().ThrowAsync<BusinessException>();
        exception.Which.ErrorCode.Should().Be(ErrorCodeEnum.RoleNotFound.ToString());
        db.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Clear_User_Roles_When_Empty_Role_List_Is_Provided()
    {
        var existingRole = new Role { Id = 1, RoleName = "User" };
        var user = new User { Id = 7, Roles = [existingRole] };
        var db = new Mock<ITicketingDbContext>();
        db.Setup(context => context.Users).ReturnsDbSet([user]);
        db.Setup(context => context.Roles).ReturnsDbSet(Array.Empty<Role>());
        db.Setup(context => context.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var handler = new UpdateUserPermissionsCommandHandler(db.Object);

        await handler.Handle(new UpdateUserPermissionsCommand(user.Id, []), CancellationToken.None);

        user.Roles.Should().BeEmpty();
        db.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
