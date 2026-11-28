using Pathy.Enums.LearningRoadmap;

namespace Pathy.Entities.Learning_Roadmap
{
    public class StudentProgress
    {
        public int ProgressId { get; set; }

        public int StudentRoadmapId { get; set; }
        public int TopicId { get; set; }
        
        public DateTime CompletedAt { get; set; }

        public Status Status { get; set; }
        public StudentRoadmap StudentRoadmap { get; set; } = null!;
        public RoadmapTopic RoadmapTopic { get; set; } = null!;
    }
}
