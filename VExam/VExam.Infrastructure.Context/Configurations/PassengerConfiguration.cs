using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VExam.Infrastructure.Datamodels;

namespace VExam.Infrastructure.Context.Configurations
{
    public class PassengerConfiguration : IEntityTypeConfiguration<Passenger>
    {
        public void Configure(EntityTypeBuilder<Passenger> builder)
        {
            builder.ToTable("Passengers");
            builder.HasKey(c => c.PassengerId);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Surname)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.FlightId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(c => c.Weight)
                .IsRequired()
                .HasPrecision(10, 2);

            builder
                .HasOne(p => p.Flight)
                .WithMany(f => f.Passengers)  
                .HasForeignKey(p => p.FlightId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
