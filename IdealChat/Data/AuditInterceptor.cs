using IdealChat.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace IdealChat.Data;

public class AuditInterceptor(TimeProvider clock) : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context is null)
            return ValueTask.FromResult(result);

        var now = clock.GetUtcNow().UtcDateTime;

        foreach (var entry in context.ChangeTracker.Entries<User>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.LastSeenAt = now;
            }
        }

        foreach (var entry in context.ChangeTracker.Entries<Conversation>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.CreatedAt = now;
        }

        foreach (var entry in context.ChangeTracker.Entries<ConversationParticipant>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.JoinedAt = now;
        }

        foreach (var entry in context.ChangeTracker.Entries<Message>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.SentAt = now;
                    break;
                case EntityState.Modified when entry.Property(m => m.Content).IsModified:
                    entry.Entity.EditedAt = now;
                    break;
            }
        }

        return ValueTask.FromResult(result);
    }
}
