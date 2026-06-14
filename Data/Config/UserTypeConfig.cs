using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace College_App.Data.Config
{
    public class UserTypeConfig : IEntityTypeConfiguration<UserType>
    {
        public void Configure(EntityTypeBuilder<UserType> builder)
        {
            builder.ToTable("UserTypes");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).UseIdentityColumn();
            builder.Property(n => n.UserTypeName).IsRequired().HasMaxLength(250);
            builder.Property(n => n.Description).HasMaxLength(1500);
            
            builder.HasData(new List<UserType>()
            {
                new UserType
                {
                    Id = 1,
                    UserTypeName = "Student",
                    Description = "For Student",
                    
                },
               new UserType
                {
                    Id = 2,
                    UserTypeName = "Faculty",
                    Description = "For Faculty",

                },
               new UserType
                {
                    Id = 3,
                    UserTypeName = "Supporting Staff",
                    Description = "For Supporting Staff",

                },
              
            });

            
        }


    }
}
