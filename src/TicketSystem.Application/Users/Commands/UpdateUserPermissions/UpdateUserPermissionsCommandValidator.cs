using FluentValidation;

namespace TicketSystem.Application.Users.Commands.UpdateUserPermissions;

public class UpdateUserPermissionsCommandValidator : AbstractValidator<UpdateUserPermissionsCommand>
{
    public UpdateUserPermissionsCommandValidator()
    {
        RuleFor(command => command.UserId)
            .GreaterThan(0);

        RuleFor(command => command.RoleIds)
            .NotNull();

        RuleForEach(command => command.RoleIds)
            .GreaterThan(0);
    }
}
