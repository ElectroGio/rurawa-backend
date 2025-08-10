using System.Reflection;
using System.Runtime.Serialization;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Infrastructure.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.Property(user => user.FirstName).HasMaxLength(100);
        builder.Property(user => user.LastName).HasMaxLength(100);
        builder.Property(user => user.DocumentNumber).HasMaxLength(20).IsRequired();
        builder.Property(user => user.CountryCode).HasMaxLength(4);
        builder.Property(user => user.PhoneNumber).HasMaxLength(15);

        builder.HasIndex(user => user.DocumentNumber).IsUnique();

        builder.HasMany(user => user.Roles)
            .WithMany(role => role.Users)
            .UsingEntity(j => j.ToTable("UserRoles"));

        builder.Property(user => user.Profession).HasMaxLength(50).IsRequired(false).HasDefaultValue(null);
        builder.Property(user => user.State).HasMaxLength(100).IsRequired(false).HasDefaultValue(null);
        builder.Property(user => user.City).HasMaxLength(100).IsRequired(false).HasDefaultValue(null);
        builder.Property(user => user.DateOfBirth).HasColumnType("date").IsRequired(false).HasDefaultValue(null);
        builder.Property(user => user.BloodType).IsRequired(false).HasDefaultValue(null);
        builder.Property(user => user.IsDeleted).HasDefaultValue(false);
        builder.Property(user => user.IsActive).HasDefaultValue(true);
        builder.Property(user => user.Created)
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.Property(user => user.Modified)
            .IsRequired(false).HasDefaultValue(null)
            .HasColumnType("timestamp with time zone");
    }
}