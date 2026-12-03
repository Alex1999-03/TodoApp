using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using TodoApp.Web.Data.Entities;

namespace TodoApp.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<TodoEntity> Todos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSnakeCaseNamingConvention();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateTimestamps()
    {
        IEnumerable<EntityEntry<TodoEntity>> entries = ChangeTracker.Entries<TodoEntity>();
        foreach (EntityEntry<TodoEntity> entityEntry in entries)
        {
            if (entityEntry.State == EntityState.Added)
                entityEntry.Entity.CreatedAt = DateTime.UtcNow;
            if (entityEntry.State == EntityState.Modified)
                entityEntry.Entity.UpdatedAt = DateTime.UtcNow;
        }
    }
}
