using TicketSystem.Application.Audit.Queries.GetTicketAudits;
using TicketSystem.Application.Common.Exceptions;
using TicketSystem.Application.Common.Interfaces;
using TicketSystem.Application.Tickets.Services;
using TicketSystem.Domain.Entities;
using TicketSystem.Domain.Enums;

namespace TicketSystem.Application.UnitTests.Audit.Queries;

public class GetTicketAuditsQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_Reject_Audits_For_Ticket_Outside_User_Scope()
    {
        const long currentUserId = 42;
        const long ticketId = 10;
        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(user => user.UserId).Returns(currentUserId);
        var context = new Mock<ITicketingDbContext>();
        context.Setup(database => database.Users).ReturnsDbSet([
            new User { Id = currentUserId, Roles = [new Role { RoleName = nameof(UserRole.User) }] }
        ]);
        context.Setup(database => database.Tickets).ReturnsDbSet([
            new Ticket { Id = ticketId, CreatorId = 99, IsDeleted = false }
        ]);
        var handler = new GetTicketAuditsQueryHandler(
            context.Object,
            new TicketAccessPolicy(context.Object, currentUser.Object));

        var act = () => handler.Handle(new GetTicketAuditsQuery(ticketId), CancellationToken.None);

        await act.Should().ThrowAsync<BusinessException>()
            .Where(exception => exception.ErrorCode == ErrorCodeEnum.TicketNotFound.ToString());
        context.VerifyGet(database => database.TicketAudits, Times.Never);
    }
}
