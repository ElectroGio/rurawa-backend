using System.Text.Json;
using System.Text.Json.Serialization;
using Domain.Entities;
using Domain.Entities.JsonModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

internal sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");

        builder.Property(role => role.Name).HasMaxLength(255).IsRequired();
        builder.Property(role => role.Permissions)
            .HasConversion(
                v => JsonSerializer.Serialize(v, new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull }),
                v => JsonSerializer.Deserialize<Permissions>(v,  new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!
            ).HasColumnType("JSONB").IsRequired();
        
        builder.HasIndex(role => new { role.Name, role.CompanyId }).IsUnique();

        builder.HasOne(role => role.Company)
            .WithMany(company => company.Roles)
            .HasForeignKey(role => role.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}