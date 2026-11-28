namespace Pathy.Entities.Learning_Roadmap
{
    public class LearningResource
    {

        public int ResourceId { get; set; }

        public int TopicId { get; set; }
        public string? ResourceType { get; set; }
        public string? URL { get; set; }
        public string? ResourceTitle{ get; set; }



        public RoadmapTopic RoadmapTopic { get; set; } = null!;
    }
}
