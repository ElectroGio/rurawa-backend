using Application.Interfaces;
using Domain.Entities.Base;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public sealed class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>, IUnitOfWork
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    
    // Override SaveChanges to set CreatedAt and UpdatedAt
    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }
    
    // Override SaveChangesAsync to set CreatedAt and UpdatedAt asynchronously
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly((typeof(ApplicationDbContext).Assembly));
    }
    
    // Helper method to update timestamps
    private void UpdateTimestamps()
    {
        // Iterate over all tracked entities of type BaseEntity
        foreach (var entry in ChangeTracker.Entries<DomainBaseObject>())
        {
            if (entry.State == EntityState.Added)
            {
                // For new entities, set both CreatedAt and UpdatedAt to current UTC time
                entry.Entity.Created = DateTime.UtcNow;
                entry.Entity.Modified = DateTime.UtcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                // For modified entities, update only the UpdatedAt field
                entry.Entity.Modified = DateTime.UtcNow;
            }
        }
    }
}