using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

internal sealed class QuestionnaireAnswerConfiguration : IEntityTypeConfiguration<QuestionnaireAnswer>
{
    public void Configure(EntityTypeBuilder<QuestionnaireAnswer> builder)
    {
        builder.ToTable("QuestionnaireAnswers");

        builder.Property(a => a.TextAnswer).HasMaxLength(5000).IsRequired(false);
        builder.Property(a => a.MultipleOptionsJson).HasMaxLength(2000).IsRequired(false);
        builder.Property(a => a.NumericAnswer).IsRequired(false);
        builder.Property(a => a.DateTimeAnswer).HasColumnType("timestamp with time zone").IsRequired(false);
        builder.Property(a => a.FileUrl).HasMaxLength(1000).IsRequired(false);
        
        builder.Property(a => a.PointsAwarded).HasColumnType("decimal(10,2)").IsRequired(false);
        builder.Property(a => a.IsCorrect).IsRequired(false);
        
        builder.Property(a => a.IsDeleted).HasDefaultValue(false);
        builder.Property(a => a.Created)
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.Property(a => a.Modified)
            .IsRequired(false)
            .HasDefaultValue(null)
            .HasColumnType("timestamp with time zone");

        builder.HasOne(a => a.QuestionnaireResponse)
            .WithMany(r => r.Answers)
            .HasForeignKey(a => a.QuestionnaireResponseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Question)
            .WithMany(q => q.Answers)
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.SelectedOption)
            .WithMany()
            .HasForeignKey(a => a.SelectedOptionId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);
    }
}
