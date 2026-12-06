using FluentValidation;

namespace TicketSystem.Application.Users.Queries.GetUserList;

public class GetUserListQueryValidator : AbstractValidator<GetUserListQuery>
{
    public GetUserListQueryValidator()
    {
        RuleFor(query => query.PageIndex)
            .GreaterThanOrEqualTo(1)
            .WithMessage("页码不能小于1");
        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("每页条数必须在 1 到 100 之间");
        RuleFor(query => query.RoleId)
            .GreaterThan(0)
            .When(query => query.RoleId.HasValue);
    }
}
