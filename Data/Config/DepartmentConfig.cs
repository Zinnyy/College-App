using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace College_App.Data.Config
{
    public class DepartmentConfig : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Departments");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).UseIdentityColumn();
            builder.Property(n => n.DepartmentName).IsRequired();
            builder.Property(n => n.DepartmentName).HasMaxLength(250);
            
            builder.Property(n => n.Description).IsRequired(false).HasMaxLength(500);

            builder.HasData(new List<Department>()
            {
                new Department
                {
                    Id = 1,
                    DepartmentName = "Csc",
                    Description = "Computer Science",
                  
                },
                new Department
                {
                    Id = 2,
                    DepartmentName = "Mcb",
                    Description = "Microbiology",
                    
                }
            });
        }
    }
}
