using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VExam.Infrastructure.Datamodels;

namespace VExam.Infrastructure.Context.Configurations
{
    public class BaggageConfiguration : IEntityTypeConfiguration<Baggage>
    {
        public void Configure(EntityTypeBuilder<Baggage> builder)
        {
            builder.ToTable("Baggages");
            builder.HasKey(c => c.BaggageId);
            builder.Property(c => c.PassengerId)
                .IsRequired()
                .HasMaxLength(450);
            builder.Property(c => c.Weight)
                .IsRequired()
                .HasPrecision(10, 2);
            builder.Property(c => c.Type)
                .IsRequired()
                .HasMaxLength(100);

            builder
                .HasOne(b => b.Passenger)          
                .WithMany(p => p.Baggages)         
                .HasForeignKey(b => b.PassengerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
