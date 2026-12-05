namespace TicketSystem.Application.Tickets.Commands.SubmitResolution;

public record SubmitResolutionCommand(long TicketId) : IRequest;