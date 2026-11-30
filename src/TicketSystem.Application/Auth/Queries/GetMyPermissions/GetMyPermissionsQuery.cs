namespace TicketSystem.Application.Auth.Queries.GetMyPermissions;

public record GetMyPermissionsQuery : IRequest<IReadOnlyCollection<string>>;
