namespace Pathy.Configurations.UserMangmentConfigration
{
    public class Skill
    {
        public int SkillId { get; set; }
        public string? SkillName { get; set; }

        public string? Category { get; set; } 


        public ICollection<StudentSkill> StudentSkills { get; set; }
            = new List<StudentSkill>();
       

    }
}
