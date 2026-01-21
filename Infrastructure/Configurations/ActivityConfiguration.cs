using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ActivityConfiguration: IEntityTypeConfiguration<Activity>
{
    public void Configure(EntityTypeBuilder<Activity> builder)
    {
        builder.ToTable("Activities");
            
        builder.Property(project => project.Name).HasMaxLength(100).IsRequired();
        builder.Property(project => project.Description).HasMaxLength(500).IsRequired();
        builder.Property(project => project.StartDate).HasColumnType("date").IsRequired();
        builder.Property(project => project.EndDate).HasColumnType("date").IsRequired();
        builder.Property(project => project.Type ).IsRequired();
        
        // Foreign key relationship with Project
        builder.HasOne(a => a.Project)
            .WithMany()
            .HasForeignKey(a => a.ProjectId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasMany(a => a.AssignedUsers)
            .WithMany(u => u.Activities)
            .UsingEntity<Dictionary<string, object>>(
                "UserActivity",
                j => j.HasOne<User>().WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade),
                j => j.HasOne<Activity>().WithMany().HasForeignKey("ActivityId").OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.ToTable("UserActivities");
                    j.HasKey("UserId", "ActivityId");
                }
            );
    }
    
}