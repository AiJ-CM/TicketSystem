using Microsoft.EntityFrameworkCore.Design;

namespace TicketSystem.Infrastructure.Data;

public class TicketingDbContextFactory : IDesignTimeDbContextFactory<TicketingDbContext>
{
    public TicketingDbContext CreateDbContext(string[] args)
    {
        var connectionString = "Server=(localdb)\\mssqllocaldb;Database=TicketSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true";

        var optionsBuilder = new DbContextOptionsBuilder<TicketingDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new TicketingDbContext(optionsBuilder.Options);
    }
}