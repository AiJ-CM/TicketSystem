using TicketSystem.Application.Users.Commands.UpdateUserPermissions;

namespace TicketSystem.Application.UnitTests.Users.Commands.UpdateUserPermissions;

public class UpdateUserPermissionsCommandTests
{
    [Fact]
    public void Constructor_Should_Retain_User_And_Role_Ids()
    {
        long[] roleIds = [2, 5];

        var command = new UpdateUserPermissionsCommand(17, roleIds);

        command.UserId.Should().Be(17);
        command.RoleIds.Should().BeSameAs(roleIds);
        command.RoleIds.Should().Equal(2, 5);
    }
}
