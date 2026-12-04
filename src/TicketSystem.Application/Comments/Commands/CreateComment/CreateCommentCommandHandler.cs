namespace TicketSystem.Application.Comments.Commands.CreateComment;

public class CreateCommentCommandHandler(
    ITicketingDbContext context,
    ICurrentUser currentUser,
    ITicketAccessPolicy ticketAccessPolicy) : IRequestHandler<CreateCommentCommand, long>
{
    public async Task<long> Handle(CreateCommentCommand command, CancellationToken ct)
    {
        var visibleTickets = await ticketAccessPolicy.ApplyVisibilityAsync(context.Tickets, ct);
        var ticket = await visibleTickets.FirstOrDefaultAsync(t => t.Id == command.TicketId, ct)
            ?? throw new BusinessException(ExceptionMessages.TicketNotFound, ErrorCodeEnum.TicketNotFound);

        var comment = new TicketComment
        {
            TicketId = command.TicketId,
            CommenterId = currentUser.UserId,
            Content = command.Content,
            IsInternal = command.IsInternal
        };

        context.TicketComments.Add(comment);

        await context.SaveChangesAsync(ct);

        return comment.Id;
    }
}