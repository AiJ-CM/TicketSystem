using Microsoft.EntityFrameworkCore;
using TicketSystem.Domain.Entities;
using TicketSystem.Infrastructure.Data;

namespace TicketSystem.Application.UnitTests.Infrastructure.Data;

public class TicketingDbContextQueryFilterTests
{
    [Fact]
    public void Model_Should_Filter_SoftDeleted_Entities()
    {
        var options = new DbContextOptionsBuilder<TicketingDbContext>()
            .UseSqlServer("Server=(local);Database=TicketSystemQueryFilterTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new TicketingDbContext(options);

        AssertSoftDeleteFilter<User>(context);
        AssertSoftDeleteFilter<Ticket>(context);
        AssertSoftDeleteFilter<TicketComment>(context);
        AssertSoftDeleteFilter<Role>(context);
        AssertSoftDeleteFilter<Permission>(context);
    }

    private static void AssertSoftDeleteFilter<TEntity>(TicketingDbContext context)
        where TEntity : class, new()
    {
        var filter = context.Model.FindEntityType(typeof(TEntity))?.GetQueryFilter();
        filter.Should().NotBeNull();

        var deleted = new TEntity();
        typeof(TEntity).GetProperty(nameof(User.IsDeleted))!.SetValue(deleted, true);
        filter!.Compile().DynamicInvoke(deleted).Should().Be(false);

        var active = new TEntity();
        typeof(TEntity).GetProperty(nameof(User.IsDeleted))!.SetValue(active, false);
        filter.Compile().DynamicInvoke(active).Should().Be(true);
    }
}
