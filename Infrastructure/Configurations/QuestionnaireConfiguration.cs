using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

internal sealed class QuestionnaireConfiguration : IEntityTypeConfiguration<Questionnaire>
{
    public void Configure(EntityTypeBuilder<Questionnaire> builder)
    {
        builder.ToTable("Questionnaires");

        builder.Property(q => q.Title).HasMaxLength(300).IsRequired();
        builder.Property(q => q.Description).HasMaxLength(1000).IsRequired(false);
        
        builder.Property(q => q.IsTemplate).HasDefaultValue(false);
        builder.Property(q => q.IsActive).HasDefaultValue(true);
        builder.Property(q => q.IsDeleted).HasDefaultValue(false);
        
        builder.Property(q => q.Created)
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.Property(q => q.Modified)
            .IsRequired(false)
            .HasDefaultValue(null)
            .HasColumnType("timestamp with time zone");

        builder.HasOne(q => q.Company)
            .WithMany()
            .HasForeignKey(q => q.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(q => q.CreatedByUser)
            .WithMany()
            .HasForeignKey(q => q.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(q => q.Questions)
            .WithOne(qu => qu.Questionnaire)
            .HasForeignKey(qu => qu.QuestionnaireId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(q => q.Responses)
            .WithOne(r => r.Questionnaire)
            .HasForeignKey(r => r.QuestionnaireId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
