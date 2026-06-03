using Microsoft.EntityFrameworkCore;
using BpoTestTask.Database.Models.Base;
using BpoTestTask.Database.Models;

namespace BpoTestTask.Database;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Item> Items => Set<Item>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<User> Users => Set<User>();

    public DbSet<UserSession> UserSessions => Set<UserSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>()
            .Property(x => x.OrderNumber)
            .UseIdentityByDefaultColumn();

        modelBuilder.Entity<Order>()
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        modelBuilder.Entity<User>()
            .Property(x => x.Role)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateAuditableFields();

        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        UpdateAuditableFields();

        return base.SaveChanges();
    }

    private void UpdateAuditableFields()
    {
        var entries = ChangeTracker
            .Entries<ModelBase>()
            .Where(x => x.State is EntityState.Added or EntityState.Modified);

        var now = DateTime.UtcNow;

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.Created = now;
            }

            entry.Entity.Updated = now;
        }
    }
}
