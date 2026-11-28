using Pathy.Entities.ConceptBasedAssessment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Pathy.Configurations.ConceptBasedAssessmentConfiguration;

public class AssessmentConfiguration : IEntityTypeConfiguration<Assessment>
{
    public void Configure(EntityTypeBuilder<Assessment> builder)
    {
       
        builder.ToTable("Assessments");

        
        builder.HasKey(a => a.AssessmentId);

        
        builder.Property(a => a.Title)
            .HasMaxLength(150);

        builder.Property(a => a.AssessmentType)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasOne(a => a.CareerPath)
            .WithMany()
            .HasForeignKey(a => a.CareerPathId)
            .OnDelete(DeleteBehavior.Restrict);

       
        builder.HasMany(a => a.AssessmentAttempts)
            .WithOne(aa => aa.Assessment)
            .HasForeignKey(aa => aa.AssessmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(a => a.ConceptQuestion)
            .WithOne(cq => cq.Assessment)
            .HasForeignKey(cq => cq.AssessmentId)
            .OnDelete(DeleteBehavior.Cascade);

      
        builder.HasMany(a => a.CodingQuestion)
            .WithOne(cq => cq.Assessment)
            .HasForeignKey(cq => cq.AssessmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}