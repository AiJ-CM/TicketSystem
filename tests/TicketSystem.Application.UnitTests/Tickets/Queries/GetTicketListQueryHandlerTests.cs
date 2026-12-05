using TicketSystem.Application.Common.Interfaces;
using TicketSystem.Application.Tickets.Queries.GetTicketList;
using TicketSystem.Application.Tickets.Services;
using TicketSystem.Domain.Entities;
using TicketSystem.Domain.Enums;

namespace TicketSystem.Application.UnitTests.Tickets.Queries;

public class GetTicketListQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_Filter_Page_And_Report_Metadata()
    {
        var fixture = new Fixture();
        var creator = fixture.Build<User>()
            .With(x => x.Id, 31)
            .Without(x => x.CreatedTickets)
            .Without(x => x.AssignedTickets)
            .Without(x => x.Audits)
            .Without(x => x.Comments)
            .Without(x => x.Roles)
            .Create();
        var assignee = fixture.Build<User>()
            .With(x => x.Id, 29)
            .With(x => x.DisplayName, "???")
            .Without(x => x.CreatedTickets)
            .Without(x => x.AssignedTickets)
            .Without(x => x.Audits)
            .Without(x => x.Comments)
            .Without(x => x.Roles)
            .Create();
        var matching = fixture.Build<Ticket>()
            .With(x => x.Id, 2)
            .With(x => x.Title, "????")
            .With(x => x.Status, TicketStatus.InProgress)
            .With(x => x.CreatorId, 31)
            .With(x => x.Creator, creator)
            .With(x => x.AssigneeId, (long?)29)
            .With(x => x.Assignee, assignee)
            .With(x => x.CreatedAt, new DateTime(2026, 1, 2))
            .With(x => x.IsDeleted, false)
            .Without(x => x.Comments)
            .Without(x => x.Audits)
            .Create();
        var otherStatus = fixture.Build<Ticket>()
            .With(x => x.Id, 1)
            .With(x => x.Title, "????")
            .With(x => x.Status, TicketStatus.Open)
            .With(x => x.CreatorId, 31)
            .With(x => x.Creator, creator)
            .With(x => x.AssigneeId, (long?)null)
            .With(x => x.Assignee, (User?)null)
            .With(x => x.CreatedAt, new DateTime(2026, 1, 1))
            .With(x => x.IsDeleted, false)
            .Without(x => x.Comments)
            .Without(x => x.Audits)
            .Create();
        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(user => user.UserId).Returns(31);
        var context = new Mock<ITicketingDbContext>();
        context.Setup(x => x.Users).ReturnsDbSet([new User { Id = 31, Roles = [new Role { RoleName = nameof(UserRole.Agent) }] }]);
        context.Setup(x => x.Tickets).ReturnsDbSet([otherStatus, matching]);
        var handler = new GetTicketListQueryHandler(context.Object, new TicketAccessPolicy(context.Object, currentUser.Object));

        var result = await handler.Handle(new GetTicketListQuery { PageIndex = 1, PageSize = 10, Status = TicketStatus.InProgress, AssignedTo = 29 }, CancellationToken.None);

        result.TotalItems.Should().Be(1);
        result.TotalPages.Should().Be(1);
        result.Items.Should().ContainSingle();
        result.Items[0].Id.Should().Be(2);
        result.Items[0].Title.Should().Be("????");
        result.Items[0].AssigneeName.Should().Be("???");
    }

    [Fact]
    public async Task Handle_Should_Return_Empty_For_OutOfRange_Page()
    {
        var fixture = new Fixture();
        var onlyTicket = fixture.Build<Ticket>()
            .With(x => x.Id, 1)
            .With(x => x.Title, "????")
            .With(x => x.Status, TicketStatus.Open)
            .With(x => x.CreatorId, 31)
            .With(x => x.IsDeleted, false)
            .Without(x => x.Creator)
            .Without(x => x.Assignee)
            .Without(x => x.Comments)
            .Without(x => x.Audits)
            .Create();
        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(user => user.UserId).Returns(31);
        var context = new Mock<ITicketingDbContext>();
        context.Setup(x => x.Users).ReturnsDbSet([new User { Id = 31, Roles = [new Role { RoleName = nameof(UserRole.User) }] }]);
        context.Setup(x => x.Tickets).ReturnsDbSet([onlyTicket]);
        var handler = new GetTicketListQueryHandler(context.Object, new TicketAccessPolicy(context.Object, currentUser.Object));

        var result = await handler.Handle(new GetTicketListQuery { PageIndex = 99, PageSize = 20 }, CancellationToken.None);

        result.Items.Should().BeEmpty();
        result.TotalItems.Should().Be(1);
        result.PageIndex.Should().Be(99);
        result.TotalPages.Should().Be(1);
    }

    [Fact]
    public async Task Handle_Should_Restrict_Tickets_By_Role_And_Not_Allow_Filters_To_Expand_Access()
    {
        const long currentUserId = 50;
        var tickets = new[]
        {
            CreateTicket(1, creatorId: currentUserId, assigneeId: null),
            CreateTicket(2, creatorId: 60, assigneeId: currentUserId),
            CreateTicket(3, creatorId: 60, assigneeId: 70)
        };

        var adminResults = await GetVisibleTicketIds(nameof(UserRole.Admin), tickets, currentUserId);
        var agentResults = await GetVisibleTicketIds(nameof(UserRole.Agent), tickets, currentUserId);
        var userResults = await GetVisibleTicketIds(nameof(UserRole.User), tickets, currentUserId);

        adminResults.Should().BeEquivalentTo(new long[] { 1, 2, 3 });
        agentResults.Should().BeEquivalentTo(new long[] { 1, 2 });
        userResults.Should().BeEquivalentTo(new long[] { 1 });

        var filteredResults = await GetVisibleTicketIds(
            nameof(UserRole.User),
            tickets,
            currentUserId,
            new GetTicketListQuery { AssignedTo = 70 });
        filteredResults.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_Should_Filter_Tickets_By_CreatedBy_Title_And_Description_Substrings()
    {
        const long currentUserId = 50;
        var createdByMatch = CreateTicket(1, creatorId: currentUserId, assigneeId: null);
        createdByMatch.CreatedBy = "alice";
        createdByMatch.Title = "Password reset";
        createdByMatch.Description = "Cannot access account";
        var titleMatch = CreateTicket(2, creatorId: currentUserId, assigneeId: null);
        titleMatch.CreatedBy = "bob";
        titleMatch.Title = "Login failure";
        titleMatch.Description = "Payment issue";
        var descriptionMatch = CreateTicket(3, creatorId: currentUserId, assigneeId: null);
        descriptionMatch.CreatedBy = "charlie";
        descriptionMatch.Title = "Network outage";
        descriptionMatch.Description = "Cannot access files";
        var tickets = new[] { createdByMatch, titleMatch, descriptionMatch };

        var createdByResults = await GetVisibleTicketIds(
            nameof(UserRole.Admin), tickets, currentUserId,
            new GetTicketListQuery { SearchKey = "lic" });
        var titleResults = await GetVisibleTicketIds(
            nameof(UserRole.Admin), tickets, currentUserId,
            new GetTicketListQuery { SearchKey = "ogin" });
        var descriptionResults = await GetVisibleTicketIds(
            nameof(UserRole.Admin), tickets, currentUserId,
            new GetTicketListQuery { SearchKey = "access" });

        createdByResults.Should().Equal(1);
        titleResults.Should().Equal(2);
        descriptionResults.Should().BeEquivalentTo(new long[] { 1, 3 });
    }

    [Fact]
    public async Task Handle_Should_Filter_Tickets_By_Priority()
    {
        const long currentUserId = 50;
        var lowPriority = CreateTicket(1, creatorId: currentUserId, assigneeId: null);
        lowPriority.Priority = TicketPriority.Low;
        var urgentPriority = CreateTicket(2, creatorId: currentUserId, assigneeId: null);
        urgentPriority.Priority = TicketPriority.Urgent;

        var result = await GetVisibleTicketIds(
            nameof(UserRole.Admin),
            [lowPriority, urgentPriority],
            currentUserId,
            new GetTicketListQuery { Priority = TicketPriority.Urgent });

        result.Should().Equal(2);
    }

    private static async Task<long[]> GetVisibleTicketIds(
        string roleName,
        Ticket[] tickets,
        long currentUserId,
        GetTicketListQuery? query = null)
    {
        var currentUser = new Mock<ICurrentUser>();
        currentUser.SetupGet(user => user.UserId).Returns(currentUserId);
        var context = new Mock<ITicketingDbContext>();
        context.Setup(database => database.Users).ReturnsDbSet([
            new User { Id = currentUserId, Roles = [new Role { RoleName = roleName }] }
        ]);
        context.Setup(database => database.Tickets).ReturnsDbSet(tickets);
        var handler = new GetTicketListQueryHandler(context.Object, new TicketAccessPolicy(context.Object, currentUser.Object));

        var result = await handler.Handle(query ?? new GetTicketListQuery(), CancellationToken.None);
        return [.. result.Items.Select(ticket => ticket.Id)];
    }

    private static Ticket CreateTicket(long id, long creatorId, long? assigneeId) => new Fixture()
        .Build<Ticket>()
        .With(ticket => ticket.Id, id)
        .With(ticket => ticket.CreatorId, creatorId)
        .With(ticket => ticket.AssigneeId, assigneeId)
        .With(ticket => ticket.Assignee, (User?)null)
        .With(ticket => ticket.IsDeleted, false)
        .Without(ticket => ticket.Creator)
        .Without(ticket => ticket.Comments)
        .Without(ticket => ticket.Audits)
        .Create();
}
