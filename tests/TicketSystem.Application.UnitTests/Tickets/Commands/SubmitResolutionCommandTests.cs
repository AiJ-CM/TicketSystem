using TicketSystem.Application.Tickets.Commands.SubmitResolution;

namespace TicketSystem.Application.UnitTests.Tickets.Commands;

public class SubmitResolutionCommandTests
{
    [Fact]
    public void Constructor_Should_Retain_TicketId()
    {
        var command = new SubmitResolutionCommand(51);

        command.TicketId.Should().Be(51);
    }
}
