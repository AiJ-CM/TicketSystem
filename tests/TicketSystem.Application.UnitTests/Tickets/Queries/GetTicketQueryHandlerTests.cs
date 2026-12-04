using TicketSystem.Application.Common.Exceptions;
using TicketSystem.Application.Common.Interfaces;
using TicketSystem.Application.Tickets.Queries.GetTicket;
using TicketSystem.Application.Tickets.Services;
using TicketSystem.Domain.Entities;
using TicketSystem.Domain.Enums;

namespace TicketSystem.Application.UnitTests.Tickets.Queries;

public class GetTicketQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_Return_Ticket_Details_With_Creator_And_Assignee()
    {
        var fixture = new Fixture();
        var assignee = fixture.Build<User>()
            .With(x => x.Id, 202)
            .With(x => x.DisplayName, "Assigned agent")
            .Without(x => x.CreatedTickets)
            .Without(x => x.AssignedTickets)
            .Without(x => x.Audits)
            .Without(x => x.Comments)
            .Without(x => x.Roles)
            .Create();
        var ticket = fixture.Build<Ticket>()
            .With(x => x.Id, 17)
            .With(x => x.TicketNo, "TK-00017")
            .With(x => x.Title, "Payment failed")
            .With(x => x.Description, "Payment request timed out")
            .With(x => x.Status, TicketStatus.InProgress)
            .With(x => x.TicketType, TicketType.Bug)
            .With(x => x.Priority, TicketPriority.High)
            .With(x => x.CreatedBy, "Ticket owner")
            .With(x => x.CreatorId, 101)
            .With(x => x.AssigneeId, (long?)202)
            .With(x => x.Assignee, assignee)
            .With(x => x.IsDeleted, false)
            .Without(x => x.Creator)
            .Without(x => x.Comments)
            .Without(x => x.Audits)
            .Create();
        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(user => user.UserId).Returns(101);
        var database = new Mock<ITicketingDbContext>();
        database.Setup(context => context.Users).ReturnsDbSet([new User { Id = 101, Roles = [new Role { RoleName = nameof(UserRole.Admin) }] }]);
        database.Setup(context => context.Tickets).ReturnsDbSet([ticket]);
        var handler = new GetTicketQueryHandler(database.Object, new TicketAccessPolicy(database.Object, currentUser.Object));

        var result = await handler.Handle(new GetTicketQuery(ticket.Id), CancellationToken.None);

        result.Id.Should().Be(ticket.Id);
        result.TicketNo.Should().Be("TK-00017");
        result.Title.Should().Be("Payment failed");
        result.Description.Should().Be("Payment request timed out");
        result.Status.Should().Be(nameof(TicketStatus.InProgress));
        result.TicketType.Should().Be(nameof(TicketType.Bug));
        result.Priority.Should().Be(nameof(TicketPriority.High));
        result.CreatorName.Should().Be("Ticket owner");
        result.AssigneeName.Should().Be("Assigned agent");
    }

    [Fact]
    public async Task Handle_Should_Return_Null_Assignee_When_Ticket_Is_Unassigned()
    {
        var fixture = new Fixture();
        var ticket = fixture.Build<Ticket>()
            .With(x => x.Id, 18)
            .With(x => x.Title, "Unassigned ticket")
            .With(x => x.CreatorId, 18)
            .With(x => x.AssigneeId, (long?)null)
            .With(x => x.Assignee, (User?)null)
            .With(x => x.IsDeleted, false)
            .Without(x => x.Creator)
            .Without(x => x.Comments)
            .Without(x => x.Audits)
            .Create();
        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(user => user.UserId).Returns(18);
        var database = new Mock<ITicketingDbContext>();
        database.Setup(context => context.Users).ReturnsDbSet([new User { Id = 18, Roles = [new Role { RoleName = nameof(UserRole.User) }] }]);
        database.Setup(context => context.Tickets).ReturnsDbSet([ticket]);
        var handler = new GetTicketQueryHandler(database.Object, new TicketAccessPolicy(database.Object, currentUser.Object));

        var result = await handler.Handle(new GetTicketQuery(ticket.Id), CancellationToken.None);

        result.Id.Should().Be(ticket.Id);
        result.Title.Should().Be("Unassigned ticket");
        result.AssigneeId.Should().BeNull();
        result.AssigneeName.Should().BeNull();
    }

    [Fact]
    public async Task Handle_Should_Throw_BusinessException_When_Ticket_Does_Not_Exist()
    {
        const long missingTicketId = 404L;
        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(user => user.UserId).Returns(99);
        var database = new Mock<ITicketingDbContext>();
        database.Setup(context => context.Users).ReturnsDbSet([new User { Id = 99, Roles = [new Role { RoleName = nameof(UserRole.User) }] }]);
        database.Setup(context => context.Tickets).ReturnsDbSet([]);
        var handler = new GetTicketQueryHandler(database.Object, new TicketAccessPolicy(database.Object, currentUser.Object));

        var act = () => handler.Handle(new GetTicketQuery(missingTicketId), CancellationToken.None);

        var exception = await act.Should().ThrowAsync<BusinessException>();
        exception.Which.ErrorCode.Should().Be(ErrorCodeEnum.TicketNotFound.ToString());
        exception.Which.Message.Should().Contain(missingTicketId.ToString());
    }

    [Fact]
    public async Task Handle_Should_Hide_Ticket_When_User_Is_Not_Allowed_To_View_It()
    {
        var ticket = new Ticket { Id = 21, CreatorId = 101, AssigneeId = 202, IsDeleted = false };
        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(user => user.UserId).Returns(303);
        var database = new Mock<ITicketingDbContext>();
        database.Setup(context => context.Users).ReturnsDbSet([new User { Id = 303, Roles = [new Role { RoleName = nameof(UserRole.User) }] }]);
        database.Setup(context => context.Tickets).ReturnsDbSet([ticket]);
        var handler = new GetTicketQueryHandler(database.Object, new TicketAccessPolicy(database.Object, currentUser.Object));

        var act = () => handler.Handle(new GetTicketQuery(ticket.Id), CancellationToken.None);

        var exception = await act.Should().ThrowAsync<BusinessException>();
        exception.Which.ErrorCode.Should().Be(ErrorCodeEnum.TicketNotFound.ToString());
    }

    [Fact]
    public async Task Handle_Should_Allow_Agent_To_View_Ticket_Assigned_To_Them()
    {
        var ticket = new Ticket { Id = 22, CreatorId = 101, AssigneeId = 202, IsDeleted = false };
        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(user => user.UserId).Returns(202);
        var database = new Mock<ITicketingDbContext>();
        database.Setup(context => context.Users).ReturnsDbSet([new User { Id = 202, Roles = [new Role { RoleName = nameof(UserRole.Agent) }] }]);
        database.Setup(context => context.Tickets).ReturnsDbSet([ticket]);
        var handler = new GetTicketQueryHandler(database.Object, new TicketAccessPolicy(database.Object, currentUser.Object));

        var result = await handler.Handle(new GetTicketQuery(ticket.Id), CancellationToken.None);

        result.Id.Should().Be(ticket.Id);
    }

    [Fact]
    public async Task Handle_Should_Fall_Back_To_Assignee_Username_When_DisplayName_Is_Empty()
    {
        var ticket = new Ticket
        {
            Id = 23,
            CreatorId = 101,
            AssigneeId = 202,
            Assignee = new User { Id = 202, UserName = "agent_login", DisplayName = string.Empty },
            IsDeleted = false
        };
        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(user => user.UserId).Returns(101);
        var database = new Mock<ITicketingDbContext>();
        database.Setup(context => context.Users).ReturnsDbSet([
            new User { Id = 101, Roles = [new Role { RoleName = nameof(UserRole.Admin) }] }
        ]);
        database.Setup(context => context.Tickets).ReturnsDbSet([ticket]);
        var handler = new GetTicketQueryHandler(
            database.Object,
            new TicketAccessPolicy(database.Object, currentUser.Object));

        var result = await handler.Handle(new GetTicketQuery(ticket.Id), CancellationToken.None);

        result.AssigneeName.Should().Be("agent_login");
    }
}
