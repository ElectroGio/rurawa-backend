using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class WorkZoneConfiguration : IEntityTypeConfiguration<WorkZone>
{
    public void Configure(EntityTypeBuilder<WorkZone> builder)
    {
        builder.ToTable("WorkZones");

        builder.HasKey(wz => wz.Id);

        builder.Property(wz => wz.ProjectId)
            .IsRequired();

        builder.Property(wz => wz.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(wz => wz.Municipality)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(wz => wz.Department)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(wz => wz.Veredas)
            .IsRequired()
            .HasColumnType("text"); // Store JSON as text

        builder.Property(wz => wz.MapCoordinates)
            .HasColumnType("text"); // Store JSON as text

        builder.HasOne(wz => wz.Project)
            .WithMany()
            .HasForeignKey(wz => wz.ProjectId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }
}
