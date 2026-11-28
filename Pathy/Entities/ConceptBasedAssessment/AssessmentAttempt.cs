using CareerAI.Domain.Entities.UserManagement;

namespace Pathy.Entities.ConceptBasedAssessment
{
    public class AssessmentAttempt
    {
        public int AttemptId { get; set; }

        public int StudentId { get; set; }

        public int Assessment { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime CompletedAt { get; set; }

        public int OverallScore { get; set; }

        public ICollection<ConceptResult> ConceptResults { get; set; } = new List<ConceptResult>();
        public ICollection<ConceptAnswer> ConceptAnswers { get; set; }
       = new List<ConceptAnswer>();

        public AssessmentReport? AssessmentReport { get; set; }
        public Student Student { get; set; } = null!;

       




    }
}
