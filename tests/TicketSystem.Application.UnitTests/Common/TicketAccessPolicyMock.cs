using TicketSystem.Application.Common.Interfaces;
using TicketSystem.Domain.Entities;

namespace TicketSystem.Application.UnitTests.Common;

public static class TicketAccessPolicyMock
{
    public static ITicketAccessPolicy AllowAll()
    {
        var policy = new Mock<ITicketAccessPolicy>();
        policy.Setup(accessPolicy => accessPolicy.ApplyVisibilityAsync(
                It.IsAny<IQueryable<Ticket>>(),
                It.IsAny<CancellationToken>()))
            .Returns((IQueryable<Ticket> tickets, CancellationToken _) => Task.FromResult(tickets));

        return policy.Object;
    }
}
