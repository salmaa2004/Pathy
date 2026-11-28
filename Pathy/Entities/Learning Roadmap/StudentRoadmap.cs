using CareerAI.Domain.Entities.UserManagement;
using Pathy.Enums.LearningRoadmap;

namespace Pathy.Entities.Learning_Roadmap
{
    public class StudentRoadmap
    {
        public int StudentRoadmapId { get; set; }

        public int StudentId { get; set; }
        public int RoadmapId { get; set; }

        public Status Status { get; set; }
        public Student Student { get; set; } = null!;
        public Roadmap Roadmap { get; set; } = null!;

        public ICollection<StudentProgress> StudentProgresses { get; set; }
            = new List<StudentProgress>();
    }
}
