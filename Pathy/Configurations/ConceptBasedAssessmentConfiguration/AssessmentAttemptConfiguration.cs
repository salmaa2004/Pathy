using Pathy.Entities.ConceptBasedAssessment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Pathy.Configurations.ConceptBasedAssessmentConfiguration;

public class AssessmentAttemptConfiguration
    : IEntityTypeConfiguration<AssessmentAttempt>
{
    public void Configure(EntityTypeBuilder<AssessmentAttempt> builder)
    {
        builder.ToTable("AssessmentAttempt");

       
        builder.HasKey(a => a.AttemptId);

      
        builder.Property(a => a.StartedAt)
            .IsRequired();

        builder.Property(a => a.CompletedAt)
            .IsRequired();

       
        builder.Property(a => a.OverallScore)
            .IsRequired();

      
        builder.HasOne(a => a.Assessment)
            .WithMany(a => a.AssessmentAttempts)
            .HasForeignKey(a => a.AssessmentId)
            .OnDelete(DeleteBehavior.Restrict);

        
        builder.HasMany(a => a.ConceptResults)
            .WithOne(cr => cr.AssessmentAttempt)
            .HasForeignKey(cr => cr.AttemptId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(a => a.ConceptAnswers)
            .WithOne(ca => ca.AssessmentAttempt)
            .HasForeignKey(ca => ca.AssessmentAttemptId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.AssessmentReport)
            .WithOne(ar => ar.AssessmentAttempt)
            .HasForeignKey<AssessmentReport>(ar => ar.AttemptId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}