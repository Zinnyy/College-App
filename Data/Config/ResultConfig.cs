using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace College_App.Data.Config
{
    public class ResultConfig : IEntityTypeConfiguration<Result>
    {
        public void Configure(EntityTypeBuilder<Result> builder)
        {
            builder.ToTable("Results");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).UseIdentityColumn();

            builder.Property(x => x.Score)
                .HasPrecision(5, 2)
                .IsRequired();

            builder.Property(x => x.Grade).IsRequired();

            // Student -> Result
            builder.HasOne(r => r.Students)
                .WithMany(s => s.Results)
                .HasForeignKey(r => r.StudentId)
                .HasConstraintName("FK_Result_Student");

            // Course -> Result
            builder.HasOne(r => r.Course)
                .WithMany(c => c.Results)
                .HasForeignKey(r => r.CourseId)
                .HasConstraintName("FK_Result_Course");
        }
    }
}
