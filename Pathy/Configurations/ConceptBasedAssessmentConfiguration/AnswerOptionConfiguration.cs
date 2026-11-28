using CareerAI.Domain.Entities.ConceptBasedAssessment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pathy.Entities.ConceptBasedAssessment;

namespace CareerAI.Infrastructure.Persistence.Configurations.ConceptBasedAssessment;

public class AnswerOptionConfiguration : IEntityTypeConfiguration<AnswerOption>
{
    public void Configure(EntityTypeBuilder<AnswerOption> builder)
    {
        builder.ToTable("AnswerOptions");

        builder.HasKey(ao => ao.AnswerOptionId);

        builder.Property(ao => ao.OptionText)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(ao => ao.IsCorrect)
            .IsRequired();

        builder.HasOne(ao => ao.ConceptQuestion)
            .WithMany(cq => cq.AnswerOptions)
            .HasForeignKey(ao => ao.ConceptQuestionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}