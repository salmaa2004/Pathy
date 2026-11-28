using Pathy.Entities.ConceptBasedAssessment;

namespace CareerAI.Domain.Entities.ConceptBasedAssessment;

public class ConceptAnswer
{
    public int ConceptAnswerId { get; set; }

    public int AttemptId { get; set; }

    public int ConceptQuestionId { get; set; }

    public int SelectedOptionId { get; set; }

    public bool IsCorrect { get; set; }

 
    public AssessmentAttempt AssessmentAttempt { get; set; } = null!;

    public ConceptQuestion ConceptQuestion { get; set; } = null!;

}