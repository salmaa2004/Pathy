namespace Pathy.Entities.ConceptBasedAssessment
{
    public class AnswerOption
    {
        public int AnswerOptionId { get; set; }
        public int ConceptQuestionId { get; set; }

        public string OptionText { get; set; }

        public bool IsCorrect { get; set; }

        public ICollection<ConceptAnswer> ConceptAnswer { get; set; } = new List<ConceptAnswer>();



    }
}
