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
    }
    
}