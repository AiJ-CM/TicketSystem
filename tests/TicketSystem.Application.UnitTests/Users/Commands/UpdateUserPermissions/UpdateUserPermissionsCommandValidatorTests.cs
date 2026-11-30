using FluentValidation.TestHelper;
using TicketSystem.Application.Users.Commands.UpdateUserPermissions;

namespace TicketSystem.Application.UnitTests.Users.Commands.UpdateUserPermissions;

public class UpdateUserPermissionsCommandValidatorTests
{
    private readonly UpdateUserPermissionsCommandValidator _validator = new();

    [Fact]
    public void Valid_User_And_Role_Ids_Should_Pass()
    {
        var result = _validator.TestValidate(new UpdateUserPermissionsCommand(17, [2, 5]));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Empty_Role_List_Should_Pass()
    {
        var result = _validator.TestValidate(new UpdateUserPermissionsCommand(17, []));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void NonPositive_User_Id_Should_Fail(long userId)
    {
        var result = _validator.TestValidate(new UpdateUserPermissionsCommand(userId, [2]));

        result.ShouldHaveValidationErrorFor(command => command.UserId);
    }

    [Fact]
    public void NonPositive_Role_Id_Should_Fail_The_Invalid_Item()
    {
        var result = _validator.TestValidate(new UpdateUserPermissionsCommand(17, [2, 0]));

        result.Errors.Select(error => error.PropertyName).Should().Contain("RoleIds[1]");
    }

    [Fact]
    public void Null_Role_List_Should_Fail()
    {
        var result = _validator.TestValidate(new UpdateUserPermissionsCommand(17, null!));

        result.ShouldHaveValidationErrorFor(command => command.RoleIds);
    }
}
