using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class WorkRouteConfiguration : IEntityTypeConfiguration<WorkRoute>
{
    public void Configure(EntityTypeBuilder<WorkRoute> builder)
    {
        builder.ToTable("WorkRoutes");

        builder.HasKey(wr => wr.Id);

        builder.Property(wr => wr.ActivityId)
            .IsRequired();

        builder.Property(wr => wr.TechnicianId)
            .IsRequired();

        builder.Property(wr => wr.AssignedVeredas)
            .IsRequired()
            .HasColumnType("text"); // Store JSON as text

        builder.Property(wr => wr.FarmsCount)
            .HasDefaultValue(0);

        builder.Property(wr => wr.FarmersCount)
            .HasDefaultValue(0);

        builder.Property(wr => wr.MapRoute)
            .HasColumnType("text"); // Store JSON as text

        builder.HasOne(wr => wr.Activity)
            .WithMany()
            .HasForeignKey(wr => wr.ActivityId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(wr => wr.Technician)
            .WithMany()
            .HasForeignKey(wr => wr.TechnicianId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        // Ensure unique combination of Activity + Technician
        builder.HasIndex(wr => new { wr.ActivityId, wr.TechnicianId })
            .IsUnique();
    }
}
