using CareerAI.Domain.Entities.UserManagement;
using Pathy.Enums.UserMangment;

namespace Pathy.Configurations.UserMangmentConfigration
{
    public class StudentSkill
    {
        public int StudentSkillId { get; set; }
        public int SkillId { get; set; }
        public int StudentId { get; set; }

        public ProficencyLevel ProficencyLevel { get; set; }
        public Student Student { get; set; } = null!;
        public Skill Skill { get; set; } = null!;
    }
}
