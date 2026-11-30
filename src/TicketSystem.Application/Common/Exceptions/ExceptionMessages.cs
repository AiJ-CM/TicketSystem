namespace TicketSystem.Application.Common.Exceptions;

public static class ExceptionMessages
{
    public const string UsernameAlreadyExists = "Username already exists.";
    public const string EmailAlreadyRegistered = "Email is already registered.";
    public const string UserRoleNotConfiguredFormat = "The {0} role is not configured.";
    public const string InvalidUsernameOrPassword = "Invalid username or password";
    public const string UserProfileNotFoundFormat = "User with id '{0}' not found.";
    public const string RequestedRolesNotFound = "One or more requested roles were not found.";

    public const string TicketNotFound = "Ticket not found.";
    public const string TicketNotFoundFormat = "Ticket {0} was not found.";
    public const string TicketNotFoundKey = "The specified ticket was not found.";
    public const string UserNotFound = "User not found.";
    public const string TicketAlreadyAssigned = "Ticket is already assigned to this user.";
    public const string TicketStatusNotChangedFormat = "Ticket is already in {0} status; no change is needed.";
    public const string InvalidTicketStatusTransitionFormat = "Invalid status transition: changing from {0} to {1} is not allowed.";

    public const string CurrentHttpContextOrUserIsNull = "The current HTTP context or user is null.";
    public const string InvalidUserCredential = "The current user's credentials are invalid. Please sign in again.";
    public const string MissingUsernameClaim = "The current user is missing the username claim. Please sign in again.";

    public const string TicketAuditBuilderWrongEntity = "TicketAuditLogBuilder only supports Ticket entities.";
    public const string TicketCommentAuditBuilderWrongEntity = "TicketCommentAuditLogBuilder only supports TicketComment entities.";
    public const string UnhandledStatusCode = "Unhandled status code in custom status code pages.";
}
