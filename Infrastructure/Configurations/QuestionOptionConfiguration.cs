using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

internal sealed class QuestionOptionConfiguration : IEntityTypeConfiguration<QuestionOption>
{
    public void Configure(EntityTypeBuilder<QuestionOption> builder)
    {
        builder.ToTable("QuestionOptions");

        builder.Property(o => o.OptionText).HasMaxLength(500).IsRequired();
        builder.Property(o => o.Order).IsRequired();
        builder.Property(o => o.IsCorrect).HasDefaultValue(false);
        
        builder.Property(o => o.IsDeleted).HasDefaultValue(false);
        builder.Property(o => o.Created)
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.Property(o => o.Modified)
            .IsRequired(false)
            .HasDefaultValue(null)
            .HasColumnType("timestamp with time zone");

        builder.HasOne(o => o.Question)
            .WithMany(q => q.Options)
            .HasForeignKey(o => o.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
