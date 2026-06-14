using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace College_App.Data.Config
{
    public class EnrollmentConfig : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.ToTable("Enrollments");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).UseIdentityColumn();

            builder.Property(x => x.EnrolledDate).IsRequired();

            // Student -> Enrollment
            builder.HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .HasConstraintName("FK_Enrollment_Student");

            // Course -> Enrollment
            builder.HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .HasConstraintName("FK_Enrollment_Course");

            // Prevent duplicate enrollment
            builder.HasIndex(e => new { e.StudentId, e.CourseId })
                .IsUnique();
        }
    }
}