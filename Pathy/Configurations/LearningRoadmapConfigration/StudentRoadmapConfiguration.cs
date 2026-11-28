using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pathy.Entities.Learning_Roadmap;

namespace CareerAI.Infrastructure.Persistence.Configurations.LearningRoadmap;

public class StudentRoadmapConfiguration : IEntityTypeConfiguration<StudentRoadmap>
{
    public void Configure(EntityTypeBuilder<StudentRoadmap> builder)
    {
        builder.ToTable("StudentRoadmaps");

        builder.HasKey(sr => sr.StudentRoadmapId);

        builder.HasOne(sr => sr.Student)
            .WithMany(s => s.StudentRoadmaps)
            .HasForeignKey(sr => sr.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sr => sr.Roadmap)
            .WithMany()
            .HasForeignKey(sr => sr.RoadmapId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(sr => sr.StudentProgresses)
            .WithOne(sp => sp.StudentRoadmap)
            .HasForeignKey(sp => sp.StudentRoadmapId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}