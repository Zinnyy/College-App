using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace College_App.Data.Config
{
    public class ScheduleConfig : IEntityTypeConfiguration<Schedule>
    {
        public void Configure(EntityTypeBuilder<Schedule> builder)
        {
            builder.ToTable("Schedules");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).UseIdentityColumn();

            builder.Property(x => x.StartTime).IsRequired();
            builder.Property(x => x.EndTime).IsRequired();

            // Course -> Schedule
            builder.HasOne(s => s.Course)
                .WithMany(c => c.Schedules)
                .HasForeignKey(s => s.CourseId)
                .HasConstraintName("FK_Schedule_Course");

            // Lecturer -> Schedule
            builder.HasOne(s => s.Lecturer)
                .WithMany(l => l.Schedule)
                .HasForeignKey(s => s.LecturerId)
                .HasConstraintName("FK_Schedule_Lecturer")
                 .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
