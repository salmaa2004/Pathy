
using Pathy.Configurations.UserMangmentConfigration;

namespace CareerAI.Domain.Entities.UserManagement;

public class Student
{
   
    public int StudentId { get; set; }

   
    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? UserName { get; set; }

    public string? Email { get; set; }

    public string? PasswordHash { get; set; }

    public DateTime CreatedAt { get; set; }

    
    public StudentProfile StudentProfile { get; set; } = null!;

   

    public ICollection<CareerRecommendation> CareerRecommendations { get; set; }
        = new List<CareerRecommendation>();

    public ICollection<StudentCourse> StudentCourses { get; set; }
        = new List<StudentCourse>();

    public ICollection<StudentRoadmap> StudentRoadmaps { get; set; }
        = new List<StudentRoadmap>();

    public ICollection<JobRecommendation> JobRecommendations { get; set; }
        = new List<JobRecommendation>();

    public ICollection<CodingQuestions> CodingQuestions { get; set; }
        = new List<CodingQuestions>();

    public ICollection<CvDocument> CvDocuments { get; set; }
        = new List<CvDocument>();

    public ICollection<QuestionnaireResponse> QuestionnaireResponses { get; set; }
        = new List<QuestionnaireResponse>();

    public ICollection<StudentCareer> StudentCareers { get; set; }
        = new List<StudentCareer>();

    public ICollection<StudentSkill> StudentSkills { get; set; }
        = new List<StudentSkill>();

    public ICollection<AssessmentAttempt> AssessmentAttempts { get; set; }
        = new List<AssessmentAttempt>();
}
