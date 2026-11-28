using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pathy.Entities.Learning_Roadmap;

namespace CareerAI.Infrastructure.Persistence.Configurations.LearningRoadmap;

public class LearningResourceConfiguration : IEntityTypeConfiguration<LearningResource>
{
    public void Configure(EntityTypeBuilder<LearningResource> builder)
    {
        builder.ToTable("LearningResources");

        builder.HasKey(lr => lr.ResourceId);

        builder.Property(lr => lr.ResourceType)
            .IsRequired();

        builder.HasOne(lr => lr.RoadmapTopic)
            .WithMany(rt => rt.LearningResources)
            .HasForeignKey(lr => lr.TopicId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}