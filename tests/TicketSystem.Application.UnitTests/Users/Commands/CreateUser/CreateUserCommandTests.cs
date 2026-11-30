using TicketSystem.Application.Users.Commands.CreateUser;

namespace TicketSystem.Application.UnitTests.Users.Commands.CreateUser;

public class CreateUserCommandTests
{
    [Fact]
    public void Constructor_Should_Retain_User_And_Role_Inputs()
    {
        long[] roleIds = [2, 5];

        var command = new CreateUserCommand("alice_1", "Password9", "alice@example.com", roleIds);

        command.Username.Should().Be("alice_1");
        command.Password.Should().Be("Password9");
        command.Email.Should().Be("alice@example.com");
        command.RoleIds.Should().BeSameAs(roleIds);
        command.RoleIds.Should().Equal(2, 5);
    }
}
