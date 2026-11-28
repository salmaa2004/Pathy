using CareerAI.Domain.Entities.ConceptBasedAssessment;
using Pathy.Enums.ConceptBased;

namespace Pathy.Entities.ConceptBasedAssessment
{
    public class ConceptQuestion
    {
        public int ConceptQuestionId { get; set; }
        public int AssessmentId { get; set; }

        public int ConceptId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public DifficultyLevel? Difficulty { get; set; }

        public Concept Concept { get; set; } = null!;

     public Assessment Assessment { get; set; } = null!;

        public ICollection<ConceptAnswer> ConceptAnswers { get; set; }
            = new List<ConceptAnswer>();




    }
}
