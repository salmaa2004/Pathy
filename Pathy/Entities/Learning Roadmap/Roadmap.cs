namespace Pathy.Entities.Learning_Roadmap
{
    public class Roadmap
    {
        public int RoadmapId { get; set; }

        public int CareerPathId { get; set; }
        public string? RoadmapTitle { get; set; }

        public ICollection<RoadmapTopic> RoadmapTopics { get; set; }
            = new List<RoadmapTopic>();
        public ICollection<StudentRoadmap> StudentRoadmaps { get; set; }
    = new List<StudentRoadmap>();

        public CareerPath CareerPath { get; set; } = null!;

    }
}
