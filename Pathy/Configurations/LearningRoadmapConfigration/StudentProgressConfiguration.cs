using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pathy.Entities.Learning_Roadmap;

namespace CareerAI.Infrastructure.Persistence.Configurations.LearningRoadmap;

public class StudentProgressConfiguration : IEntityTypeConfiguration<StudentProgress>
{
    public void Configure(EntityTypeBuilder<StudentProgress> builder)
    {
        builder.ToTable("StudentProgresses");

        builder.HasKey(sp => sp.ProgressId);

        builder.Property(sp => sp.Status)
            .IsRequired();

        builder.HasOne(sp => sp.StudentRoadmap)
            .WithMany(sr => sr.StudentProgresses)
            .HasForeignKey(sp => sp.StudentRoadmapId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(sp => sp.RoadmapTopic)
            .WithMany()
            .HasForeignKey(sp => sp.TopicId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}