using Microsoft.EntityFrameworkCore.Diagnostics;
using TicketSystem.Domain.Entities.Common;
using TicketSystem.Infrastructure.AuditBuilders;

namespace TicketSystem.Infrastructure.Data;

public class AuditableEntityInterceptor(
    ICurrentUser currentUser,
    IAuditBuilderFactory auditFactory,
    TimeProvider timeProvider) : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is TicketingDbContext ticketContext)
        {
            var allEntries = ticketContext.ChangeTracker.Entries().ToList();
            var hasAuditableChanges = allEntries.Any(entry =>
                entry.Entity is BaseEntity
                && entry.Entity is not User
                && entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted);

            if (hasAuditableChanges)
            {
                var now = timeProvider.GetUtcNow().UtcDateTime;
                var user = currentUser.UserName;
                var userId = currentUser.UserId;

                UpdateAuditableEntities(allEntries, user, now);
                CreateTicketAudit(allEntries, userId);
            }
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void UpdateAuditableEntities(List<EntityEntry> entries, string user, DateTime now)
    {
        foreach (var entry in entries)
        {
            if (entry.Entity is BaseEntity baseEntity && entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                baseEntity.IsDeleted = true;
                baseEntity.DeletedAt = now;
                baseEntity.DeletedBy = user;
            }

            if (entry.Entity is AuditEntity auditEntity)
            {
                if (entry.State == EntityState.Added)
                {
                    auditEntity.CreatedAt = now;
                    auditEntity.CreatedBy = user;
                    auditEntity.UpdatedAt = now;
                    auditEntity.UpdatedBy = user;
                }
                else if (entry.State == EntityState.Modified)
                {
                    auditEntity.UpdatedAt = now;
                    auditEntity.UpdatedBy = user;
                }
            }
        }
    }

    private void CreateTicketAudit(List<EntityEntry> entries, long userId)
    {
        foreach (var entry in entries)
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified))
            {
                continue;
            }

            if (entry.Entity is TicketAudit)
            {
                continue;
            }

            auditFactory.BuildAudit(entry, userId);
        }
    }
}