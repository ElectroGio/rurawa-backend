using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

internal sealed class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("Companies");

        builder.Property(company => company.Name).HasMaxLength(255).IsRequired();
        builder.Property(company => company.TaxId).HasMaxLength(15).IsRequired();
        builder.Property(company => company.BusinessCategory).HasMaxLength(255);
        builder.Property(company => company.BusinessSector).HasMaxLength(255);
        builder.Property(company => company.EmployeeSize).HasMaxLength(10);
        builder.OwnsOne(company => company.Address, addressBuilder =>
        {
            addressBuilder.Property(address => address.Street).HasColumnName("Street").HasMaxLength(255);
            addressBuilder.Property(address => address.City).HasColumnName("City").HasMaxLength(100);
            addressBuilder.Property(address => address.State).HasColumnName("State").HasMaxLength(100);
            addressBuilder.Property(address => address.Country).HasColumnName("Country").HasMaxLength(100);
        });
        builder.Property(company => company.ReasonForUse).HasMaxLength(255).IsRequired(false).HasDefaultValue(null);
        builder.Property(company => company.ProfileDescription).HasMaxLength(255).IsRequired(false).HasDefaultValue(null);
        builder.Property(company => company.PersonType).HasMaxLength(1).IsRequired(false).HasDefaultValue("0");
        builder.Property(company => company.MainCrops).IsRequired(false).HasDefaultValue(null);
        
        builder.HasIndex(company => company.TaxId).IsUnique();
            
        
        
        
    }
}