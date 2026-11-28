using CareerAI.Domain.Entities.ConceptBasedAssessment;

namespace Pathy.Entities.ConceptBasedAssessment
{
    public class ConceptResult
    {
        public int ConceptResultId { get; set; }

        public int AttemptId { get; set; }
        public int ConceptId { get; set; }
        public int Score { get; set; }
        public int UnderstandingLevel { get; set; }
        public bool HasMisconceptions { get; set; }




        public AssessmentAttempt AssessmentAttempt { get; set; } = null!;
        public Concept Concept { get; set; } = null!;
    }
}
