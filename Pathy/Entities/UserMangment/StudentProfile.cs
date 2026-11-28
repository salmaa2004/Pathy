using CareerAI.Domain.Entities.UserManagement;
using Pathy.Enums.UserMangment;

namespace Pathy.Configurations.UserMangmentConfigration
{
    public class StudentProfile
    {
        public int ProfileId { get; set; }
        public int StudentId { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ExpperincedLevel? ExperiencedLevel { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();

    }
}
