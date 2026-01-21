using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ProjectTeamMemberConfiguration : IEntityTypeConfiguration<ProjectTeamMember>
{
    public void Configure(EntityTypeBuilder<ProjectTeamMember> builder)
    {
        builder.ToTable("ProjectTeamMembers");

        builder.HasKey(ptm => ptm.Id);

        builder.Property(ptm => ptm.ProjectId)
            .IsRequired();

        builder.Property(ptm => ptm.UserId)
            .IsRequired();

        builder.Property(ptm => ptm.Role)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasOne(ptm => ptm.Project)
            .WithMany()
            .HasForeignKey(ptm => ptm.ProjectId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(ptm => ptm.User)
            .WithMany()
            .HasForeignKey(ptm => ptm.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        // Ensure unique combination of Project + User + Role
        builder.HasIndex(ptm => new { ptm.ProjectId, ptm.UserId, ptm.Role })
            .IsUnique();
    }
}
