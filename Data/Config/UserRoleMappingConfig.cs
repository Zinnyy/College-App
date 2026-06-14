using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace College_App.Data.Config
{
    public class UserRoleMappingConfig : IEntityTypeConfiguration<UserRoleMapping>
    {
        public void Configure(EntityTypeBuilder<UserRoleMapping> builder)
        {
            builder.ToTable("UserRoleMapping");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).UseIdentityColumn();
            builder.HasIndex(n => new { n.UserId, n.RoleId }, "?Uk-UserRoleMapping").IsUnique();
            builder.Property(n => n.UserId).IsRequired();
            builder.Property(n => n.RoleId).IsRequired();

            builder.HasOne(n => n.Role)
                .WithMany(n => n.UserRoleMappings)
                .HasForeignKey(n => n.RoleId)
                .HasConstraintName("FK_UserMapping_Role");

            builder.HasOne(n => n.User)
                .WithMany(n => n.UserRoleMappings)
                .HasForeignKey(n => n.UserId)
                .HasConstraintName("FK_RoleMapping_User");
        }
    }
}
