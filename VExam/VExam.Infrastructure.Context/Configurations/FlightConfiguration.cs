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
    public class FlightConfiguration : IEntityTypeConfiguration<Flight>
    {
        public void Configure(EntityTypeBuilder<Flight> builder)
        {
            builder.ToTable("Flights");
            builder.HasKey(c => c.FlightId);

            builder.Property(c => c.Departure)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Arrival)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.FlightDate)
                .IsRequired();

            builder.HasMany(f => f.Passengers)
               .WithOne()
               .HasForeignKey(p => p.FlightId)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
