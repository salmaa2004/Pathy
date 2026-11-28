namespace Pathy.Entities.ConceptBasedAssessment
{
    public class AssessmentReport
    {
        public int ReportId { get; set; }

        public int AttemptId { get; set; }
        public string WeakConcepts { get; set; }
        public string Feedback { get; set; } = string.Empty;

        public DateTime GeneratedAt { get; set; }
        public string? Misconceptions { get; set; }

        
        public AssessmentAttempt AssessmentAttempt { get; set; } = null!;
       
    }
}

