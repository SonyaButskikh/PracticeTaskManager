using Microsoft.EntityFrameworkCore;
using PracticeTaskManager.Domain.Entities;

namespace PracticeTaskManager.Infrastructure.Data;

public sealed class AppDbContext : DbContext
{
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();
    public DbSet<User> Users => Set<User>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override int SaveChanges()
    {
        ApplyAudit();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAudit();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAudit()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is not PracticeTaskManager.Domain.Common.AuditableEntity auditable)
                continue;

            if (entry.State == EntityState.Added)
                auditable.CreatedAt = now;

            if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
                auditable.UpdatedAt = now;
        }
    }
}