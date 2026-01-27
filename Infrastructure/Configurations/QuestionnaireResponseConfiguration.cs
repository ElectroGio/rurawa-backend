using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

internal sealed class QuestionnaireResponseConfiguration : IEntityTypeConfiguration<QuestionnaireResponse>
{
    public void Configure(EntityTypeBuilder<QuestionnaireResponse> builder)
    {
        builder.ToTable("QuestionnaireResponses");

        builder.Property(r => r.StartedAt).HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(r => r.CompletedAt).HasColumnType("timestamp with time zone").IsRequired(false);
        builder.Property(r => r.IsCompleted).HasDefaultValue(false);
        
        builder.Property(r => r.ValidationDateTime).HasColumnType("timestamp with time zone").IsRequired(false);
        builder.Property(r => r.Location).HasMaxLength(500).IsRequired(false);
        builder.Property(r => r.Latitude).HasColumnType("decimal(10,8)").IsRequired(false);
        builder.Property(r => r.Longitude).HasColumnType("decimal(11,8)").IsRequired(false);
        builder.Property(r => r.PhotoUrl).HasMaxLength(1000).IsRequired(false);
        builder.Property(r => r.TrainerSignatureUrl).HasMaxLength(1000).IsRequired(false);
        
        builder.Property(r => r.TotalScore).HasColumnType("decimal(10,2)").IsRequired(false);
        builder.Property(r => r.MaxPossibleScore).HasColumnType("decimal(10,2)").IsRequired(false);
        
        builder.Property(r => r.IsDeleted).HasDefaultValue(false);
        builder.Property(r => r.Created)
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.Property(r => r.Modified)
            .IsRequired(false)
            .HasDefaultValue(null)
            .HasColumnType("timestamp with time zone");

        builder.HasOne(r => r.Questionnaire)
            .WithMany(q => q.Responses)
            .HasForeignKey(r => r.QuestionnaireId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.RespondentUser)
            .WithMany()
            .HasForeignKey(r => r.RespondentUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Answers)
            .WithOne(a => a.QuestionnaireResponse)
            .HasForeignKey(a => a.QuestionnaireResponseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
