using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pathy.Entities.Learning_Roadmap;

namespace CareerAI.Infrastructure.Persistence.Configurations.LearningRoadmap;

public class RoadmapTopicConfiguration : IEntityTypeConfiguration<RoadmapTopic>
{
    public void Configure(EntityTypeBuilder<RoadmapTopic> builder)
    {
        builder.ToTable("RoadmapTopics");

        builder.HasKey(rt => rt.TopicId);

        builder.HasOne(rt => rt.Roadmap)
            .WithMany(r => r.RoadmapTopics)
            .HasForeignKey(rt => rt.RoadmapId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(rt => rt.LearningResources)
            .WithOne(lr => lr.RoadmapTopic)
            .HasForeignKey(lr => lr.TopicId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}