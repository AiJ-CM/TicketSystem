using FluentValidation.TestHelper;
using TicketSystem.Application.Users.Commands.CreateUser;

namespace TicketSystem.Application.UnitTests.Users.Commands.CreateUser;

public class CreateUserCommandValidatorTests
{
    private readonly CreateUserCommandValidator _validator = new();

    [Fact]
    public void Valid_User_And_Roles_Should_Pass()
    {
        var result = _validator.TestValidate(new CreateUserCommand("alice_1", "Password9", "alice@example.com", [2]));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("alice-name")]
    public void Invalid_Username_Should_Fail(string username)
    {
        var result = _validator.TestValidate(new CreateUserCommand(username, "Password9", "alice@example.com", [2]));

        result.ShouldHaveValidationErrorFor(command => command.Username);
    }

    [Theory]
    [InlineData("")]
    [InlineData("short1")]
    [InlineData("Password")]
    public void Invalid_Password_Should_Fail(string password)
    {
        var result = _validator.TestValidate(new CreateUserCommand("alice_1", password, "alice@example.com", [2]));

        result.ShouldHaveValidationErrorFor(command => command.Password);
    }

    [Fact]
    public void Invalid_Email_Should_Fail()
    {
        var result = _validator.TestValidate(new CreateUserCommand("alice_1", "Password9", "invalid-email", [2]));

        result.ShouldHaveValidationErrorFor(command => command.Email);
    }

    [Fact]
    public void Missing_Role_Should_Fail()
    {
        var result = _validator.TestValidate(new CreateUserCommand("alice_1", "Password9", "alice@example.com", []));

        result.ShouldHaveValidationErrorFor(command => command.RoleIds);
    }

    [Fact]
    public void NonPositive_Role_Id_Should_Fail()
    {
        var result = _validator.TestValidate(new CreateUserCommand("alice_1", "Password9", "alice@example.com", [0]));

        result.Errors.Select(error => error.PropertyName).Should().Contain("RoleIds[0]");
    }

    [Fact]
    public void Null_Role_List_Should_Fail()
    {
        var result = _validator.TestValidate(new CreateUserCommand("alice_1", "Password9", "alice@example.com", null!));

        result.ShouldHaveValidationErrorFor(command => command.RoleIds);
    }
}
