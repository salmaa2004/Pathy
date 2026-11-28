using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Pathy.Configurations.UserMangmentConfigration
{
    public class StudentProfileConfiguration : IEntityTypeConfiguration<StudentProfile>
    {
        public void Configure(EntityTypeBuilder<StudentProfile> builder)
        {
            builder.ToTable("StudentProfiles");

            builder.HasKey(sp => sp.ProfileId);

            builder.Property(sp => sp.ExperiencedLevel)
                .IsRequired();

            builder.Property(sp => sp.UpdatedAt)
                .IsRequired();

            builder.HasOne(sp => sp.Student)
                .WithOne(s => s.StudentProfile)
                .HasForeignKey<StudentProfile>(sp => sp.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
