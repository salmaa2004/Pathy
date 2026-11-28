namespace Pathy.Entities.Learning_Roadmap
{
    public class RoadmapTopic
    {
        public int TopicId { get; set; }

        public int RoadmapId { get; set; }
        public string Description { get; set; } = null!;
        public string TopicName { get; set; } = null!;
        public int  SequenceOrder { get; set; }




        public Roadmap Roadmap { get; set; } = null!;

        public ICollection<LearningResource> LearningResources { get; set; }
            = new List<LearningResource>();
        public ICollection<StudentProgress> StudentProgress { get; set; }
            = new List<StudentProgress>();
    }
}
