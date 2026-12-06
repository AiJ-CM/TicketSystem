using TicketSystem.Application.Users.Dtos;
using TicketSystem.Application.Users.Mappers;

namespace TicketSystem.Application.Users.Queries.GetUserDetails;

public class GetUserDetailsQueryHandler(ITicketingDbContext context)
    : IRequestHandler<GetUserDetailsQuery, UserDetailDto>
{
    public async Task<UserDetailDto> Handle(GetUserDetailsQuery request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .Include(existingUser => existingUser.Roles)
            .AsNoTracking()
            .FirstOrDefaultAsync(existingUser => existingUser.Id == request.Id, cancellationToken)
            ?? throw new BusinessException(ExceptionMessages.UserNotFound, ErrorCodeEnum.UserNotFound);

        return UserDetailMapper.ToDto(user);
    }
}
