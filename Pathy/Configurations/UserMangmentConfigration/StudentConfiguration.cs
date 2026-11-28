using CareerAI.Domain.Entities.UserManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pathy.Configurations.UserMangmentConfigration;

namespace CareerAI.Infrastructure.Persistence.Configurations.UserManagement;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");

        builder.HasKey(s => s.StudentId);

        builder.Property(s => s.FirstName)
            .HasMaxLength(50);

        builder.Property(s => s.LastName)
            .HasMaxLength(50);

        builder.Property(s => s.UserName)
            .HasMaxLength(50);

        builder.Property(s => s.Email)
            .HasMaxLength(100);

        builder.Property(s => s.PasswordHash)
            .IsRequired();

        builder.Property(s => s.CreatedAt)
            .IsRequired();

        builder.HasOne(s => s.StudentProfile)
            .WithOne(sp => sp.Student)
            .HasForeignKey<StudentProfile>(sp => sp.StudentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}