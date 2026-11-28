using Pathy.Entities.ConceptBasedAssessment;

namespace CareerAI.Domain.Entities.ConceptBasedAssessment;

public class Concept
{
    public int ConceptId { get; set; }

    public string ConceptName { get; set; } = string.Empty;


    public ICollection<ConceptQuestion> ConceptQuestions { get; set; }
        = new List<ConceptQuestion>();

    public ICollection<ConceptResult> ConceptResults { get; set; }
        = new List<ConceptResult>();
}