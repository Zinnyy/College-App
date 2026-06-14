using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace College_App.Data.Config
{
    public class PaymentConfig : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).UseIdentityColumn();


            builder.Property(x => x.Amount)
                .HasPrecision(10, 2)
                .IsRequired();
            builder.Property(p => p.Reference).IsRequired();
            builder.Property(p => p.PaymentGateway).IsRequired();
            builder.Property(p => p.CreatedDate).IsRequired();

            builder.Property(x => x.Status).IsRequired();
            builder.Property(x => x.PaymentDate).IsRequired();

            // Student -> Payment
            builder.HasOne(p => p.Students)
                .WithMany(s => s.Payments)
                .HasForeignKey(p => p.StudentId)
                .HasConstraintName("FK_Payment_Student");
        }
    }
}
