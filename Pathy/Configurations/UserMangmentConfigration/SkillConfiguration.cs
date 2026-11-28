using CareerAI.Domain.Entities.UserManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pathy.Configurations.UserMangmentConfigration;

namespace CareerAI.Infrastructure.Persistence.Configurations.UserManagement;

public class SkillConfiguration : IEntityTypeConfiguration<Skill>
{
    public void Configure(EntityTypeBuilder<Skill> builder)
    {
        builder.ToTable("Skills");

        builder.HasKey(s => s.SkillId);

       
        builder.Property(s => s.SkillName)
            .IsRequired()
            .HasMaxLength(100);

        
        builder.Property(s => s.Category)
            .HasMaxLength(100);

       
        builder.HasMany(s => s.StudentSkills)
            .WithOne(ss => ss.Skill)
            .HasForeignKey(ss => ss.SkillId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}