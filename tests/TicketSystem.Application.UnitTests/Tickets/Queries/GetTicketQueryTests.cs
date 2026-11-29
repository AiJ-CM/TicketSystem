using TicketSystem.Application.Tickets.Queries.GetTicket;

namespace TicketSystem.Application.UnitTests.Tickets.Queries;

public class GetTicketQueryTests
{
    [Fact]
    public void Constructor_Should_Retain_Ticket_Id()
    {
        const long ticketId = 42L;

        var query = new GetTicketQuery(ticketId);

        query.Id.Should().Be(ticketId);
    }
}