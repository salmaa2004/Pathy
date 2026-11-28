using CareerAI.Domain.Entities.LearningRoadmap;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pathy.Entities.Learning_Roadmap;

namespace CareerAI.Infrastructure.Persistence.Configurations.LearningRoadmap;

public class RoadmapConfiguration : IEntityTypeConfiguration<Roadmap>
{
    public void Configure(EntityTypeBuilder<Roadmap> builder)
    {
        builder.ToTable("Roadmaps");

        builder.HasKey(r => r.RoadmapId);

        builder.HasOne<CareerPath>()
            .WithMany()
            .HasForeignKey(r => r.CareerPathId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.RoadmapTopics)
            .WithOne(rt => rt.Roadmap)
            .HasForeignKey(rt => rt.RoadmapId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}