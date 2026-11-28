using CareerAI.Domain.Entities.ConceptBasedAssessment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pathy.Entities.ConceptBasedAssessment;

namespace CareerAI.Infrastructure.Persistence.Configurations.ConceptBasedAssessment;

public class ConceptResultConfiguration : IEntityTypeConfiguration<ConceptResult>
{
    public void Configure(EntityTypeBuilder<ConceptResult> builder)
    {
        builder.ToTable("ConceptResults");

        builder.HasKey(cr => cr.ConceptResultId);

        builder.HasOne(cr => cr.AssessmentAttempt)
            .WithMany(aa => aa.ConceptResults)
            .HasForeignKey(cr => cr.AttemptId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cr => cr.Concept)
            .WithMany()
            .HasForeignKey(cr => cr.ConceptId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}