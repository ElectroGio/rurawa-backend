using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

internal sealed class ProjectConfiguration: IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");
        
        builder.Property(project => project.Name).HasMaxLength(100).IsRequired();
        builder.Property(project => project.Description).HasMaxLength(500).IsRequired();
        builder.Property(project => project.Location).HasMaxLength(70).IsRequired();
        builder.Property(project => project.StartDate).HasColumnType("date").IsRequired();
        builder.Property(project => project.EndDate).HasColumnType("date").IsRequired();
        builder.Property(project => project.ManagerId).IsRequired();
        builder.Property(project => project.ImageUrl).IsRequired(); 
        builder.Property(project => project.State ).IsRequired();
        
    }
}