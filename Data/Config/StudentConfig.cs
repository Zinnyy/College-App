using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace College_App.Data.Config
{
    public class StudentConfig: IEntityTypeConfiguration<Students>
    {
        public void Configure(EntityTypeBuilder<Students> builder)
        {
            builder.ToTable("Students");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).UseIdentityColumn();
            builder.Property(n => n.Name).IsRequired();
            builder.Property(n => n.Name).HasMaxLength(250);
            builder.Property(n => n.Address).IsRequired(false).HasMaxLength(500);
            builder.Property(n => n.Email).IsRequired().HasMaxLength(250);

            builder.HasData(new List<Students>()
            {
                new Students
                {
                    Id = 1,
                    Name = "ZinnyUba",
                    Email = "emmanuel@gmail.com",
                    Address =" Lagos",
                    DepartmentId = 1
                },
                new Students
                {
                    Id = 2,
                    Name = "MaryOlolade",
                    Email = "mary@gmail.com",
                    Address = "Ogun",
                    DepartmentId = 2

                }
            });

            builder.HasOne(n => n.Department)
                .WithMany(n => n.Students)
                .HasForeignKey(n => n.DepartmentId)
                .HasConstraintName("FK_Students_Departments")
                .OnDelete(DeleteBehavior.SetNull);

            // Student -> Enrollments
            builder.HasMany(s => s.Enrollments)
                .WithOne(e => e.Student)
                .HasForeignKey(e => e.StudentId);

            // Student -> Results
            builder.HasMany(s => s.Results)
                .WithOne(r => r.Students)
                .HasForeignKey(r => r.StudentId);

            // Student -> Payments
            builder.HasMany(s => s.Payments)
                .WithOne(p => p.Students)
                .HasForeignKey(p => p.StudentId);
        }


    }
}
