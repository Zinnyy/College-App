using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace College_App.Data.Config
{
    public class CourseConfig : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("Course");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).UseIdentityColumn();

            builder.Property(x => x.CourseName).IsRequired();
            builder.Property(x => x.CourseCode).IsRequired();

            builder.Property(x => x.IsActive).IsRequired();
            builder.Property(x => x.IsDeleted).IsRequired();
            builder.Property(x => x.CreatedDate).IsRequired();

            //Relationship
            builder.HasOne(c => c.Department).
                WithMany(c => c.Courses)
                .HasForeignKey(c => c.DepartmentId)
                .HasConstraintName("Fk_Course_Department");
        }
    }
}
