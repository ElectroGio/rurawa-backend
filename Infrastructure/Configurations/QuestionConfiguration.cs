using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

internal sealed class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("Questions");

        builder.Property(q => q.QuestionText).HasMaxLength(1000).IsRequired();
        builder.Property(q => q.Description).HasMaxLength(500).IsRequired(false);
        builder.Property(q => q.Type).IsRequired();
        builder.Property(q => q.Order).IsRequired();
        builder.Property(q => q.IsRequired).HasDefaultValue(false);
        
        builder.Property(q => q.MinScale).IsRequired(false);
        builder.Property(q => q.MaxScale).IsRequired(false);
        builder.Property(q => q.MinScaleLabel).HasMaxLength(100).IsRequired(false);
        builder.Property(q => q.MaxScaleLabel).HasMaxLength(100).IsRequired(false);
        builder.Property(q => q.MaxRating).IsRequired(false);
        builder.Property(q => q.Points).HasColumnType("decimal(10,2)").IsRequired(false);
        
        builder.Property(q => q.IsDeleted).HasDefaultValue(false);
        builder.Property(q => q.Created)
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.Property(q => q.Modified)
            .IsRequired(false)
            .HasDefaultValue(null)
            .HasColumnType("timestamp with time zone");

        builder.HasOne(q => q.Questionnaire)
            .WithMany(quest => quest.Questions)
            .HasForeignKey(q => q.QuestionnaireId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(q => q.Options)
            .WithOne(o => o.Question)
            .HasForeignKey(o => o.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(q => q.Answers)
            .WithOne(a => a.Question)
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
