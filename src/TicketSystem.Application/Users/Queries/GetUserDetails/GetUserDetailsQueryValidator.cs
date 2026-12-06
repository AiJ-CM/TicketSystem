using FluentValidation;

namespace TicketSystem.Application.Users.Queries.GetUserDetails;

public class GetUserDetailsQueryValidator : AbstractValidator<GetUserDetailsQuery>
{
    public GetUserDetailsQueryValidator()
    {
        RuleFor(query => query.Id)
            .GreaterThan(0)
            .WithMessage("用户ID必须大于0");
    }
}
