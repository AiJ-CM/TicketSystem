using TicketSystem.Application.Comments.Commands.CreateComment;
using TicketSystem.Application.Common.Exceptions;
using TicketSystem.Application.Common.Interfaces;
using TicketSystem.Application.Tickets.Services;
using TicketSystem.Domain.Entities;
using TicketSystem.Domain.Enums;

namespace TicketSystem.Application.UnitTests.Comments.Commands.CreateComment;

public class CreateCommentCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_Associate_Comment_With_Ticket_And_Current_User()
    {
        var fixture = new Fixture();
        var ticket = fixture.Build<Ticket>()
            .With(x => x.Id, 10)
            .With(x => x.Title, "Payment issue")
            .Without(x => x.Creator)
            .Without(x => x.Assignee)
            .Without(x => x.Comments)
            .Without(x => x.Audits)
            .Create();
        var db = new Mock<ITicketingDbContext>();
        db.Setup(x => x.Tickets).ReturnsDbSet([ticket]);
        TicketComment? added = null;
        db.Setup(x => x.TicketComments.Add(It.IsAny<TicketComment>())).Callback<TicketComment>(c => { added = c; c.Id = 88; });
        db.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var current = new Mock<ICurrentUser>();
        current.SetupGet(x => x.UserId).Returns(42);
        var handler = new CreateCommentCommandHandler(db.Object, current.Object, TicketAccessPolicyMock.AllowAll());

        var id = await handler.Handle(new CreateCommentCommand(10, "Investigating", true), CancellationToken.None);

        id.Should().Be(88);
        added.Should().NotBeNull();
        added!.TicketId.Should().Be(10);
        added.CommenterId.Should().Be(42);
        added.Content.Should().Be("Investigating");
        added.IsInternal.Should().BeTrue();
        db.Verify(x => x.TicketComments.Add(It.Is<TicketComment>(c => c.TicketId == 10 && c.CommenterId == 42)), Times.Once);
        db.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Reject_Missing_Ticket_Without_Persisting()
    {
        var db = new Mock<ITicketingDbContext>();
        db.Setup(x => x.Tickets).ReturnsDbSet(Array.Empty<Ticket>());
        var current = new Mock<ICurrentUser>();
        current.SetupGet(x => x.UserId).Returns(42);
        var handler = new CreateCommentCommandHandler(db.Object, current.Object, TicketAccessPolicyMock.AllowAll());

        var act = async () => await handler.Handle(new CreateCommentCommand(999, "No ticket", false), CancellationToken.None);

        await act.Should().ThrowAsync<BusinessException>()
            .Where(x => x.ErrorCode == ErrorCodeEnum.TicketNotFound.ToString());
        db.Verify(x => x.TicketComments.Add(It.IsAny<TicketComment>()), Times.Never);
        db.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Surface_SaveFailure()
    {
        var db = new Mock<ITicketingDbContext>();
        var fixture = new Fixture();
        var ticket = fixture.Build<Ticket>()
            .With(x => x.Id, 10)
            .Without(x => x.Creator)
            .Without(x => x.Assignee)
            .Without(x => x.Comments)
            .Without(x => x.Audits)
            .Create();
        db.Setup(x => x.Tickets).ReturnsDbSet([ticket]);
        db.Setup(x => x.TicketComments).ReturnsDbSet(Array.Empty<TicketComment>());
        db.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("database unavailable"));
        var current = new Mock<ICurrentUser>();
        current.SetupGet(x => x.UserId).Returns(42);
        var handler = new CreateCommentCommandHandler(db.Object, current.Object, TicketAccessPolicyMock.AllowAll());

        var act = async () => await handler.Handle(new CreateCommentCommand(10, "Comment", false), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("database unavailable");
    }

    [Fact]
    public async Task Handle_Should_Reject_Comment_On_Ticket_Outside_User_Scope()
    {
        var db = new Mock<ITicketingDbContext>();
        db.Setup(context => context.Users).ReturnsDbSet([
            new User { Id = 42, Roles = [new Role { RoleName = nameof(UserRole.User) }] }
        ]);
        db.Setup(context => context.Tickets).ReturnsDbSet([
            new Ticket { Id = 10, CreatorId = 99, IsDeleted = false }
        ]);
        var current = new Mock<ICurrentUser>();
        current.SetupGet(user => user.UserId).Returns(42);
        var handler = new CreateCommentCommandHandler(
            db.Object,
            current.Object,
            new TicketAccessPolicy(db.Object, current.Object));

        var act = () => handler.Handle(new CreateCommentCommand(10, "Not allowed", false), CancellationToken.None);

        await act.Should().ThrowAsync<BusinessException>()
            .Where(exception => exception.ErrorCode == ErrorCodeEnum.TicketNotFound.ToString());
        db.Verify(context => context.TicketComments.Add(It.IsAny<TicketComment>()), Times.Never);
        db.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}