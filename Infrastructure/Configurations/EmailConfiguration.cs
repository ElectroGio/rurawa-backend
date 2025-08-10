using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Infrastructure.Configurations;

internal sealed class EmailConfiguration : IEntityTypeConfiguration<Email>
{
    public void Configure(EntityTypeBuilder<Email> builder)
    {
        builder.ToTable("Emails");
            
        builder.Property(email => email.EmailAddress).HasMaxLength(255).IsRequired();
            
        builder.HasIndex(email => email.EmailAddress).IsUnique();
            
        builder.HasOne(email => email.User)
            .WithMany(user => user.Emails)
            .HasForeignKey(email => email.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}