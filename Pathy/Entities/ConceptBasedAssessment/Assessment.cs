namespace Pathy.Entities.ConceptBasedAssessment
{
    public class Assessment
    {
        public int AssessmentId { get; set; }
        public int CareerPathId { get; set; }
        public string? Title { get; set; }
        public string AssessmentType { get; set; }

        public ICollection<AssessmentAttempt> AssessmentAttempts { get; set; }
      = new List<AssessmentAttempt>();

        public ICollection<ConceptQuestion> ConceptQuestion { get; set; }
      = new List<ConceptQuestion>();

        public ICollection<CodingQuestion> CodingQuestion { get; set; }
    = new List<CodingQuestion>();

        public ICollection<CareerPath> CareerPath { get; set; }
    = new List<CareerPath>();



        


    }
}
