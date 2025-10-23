using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Infrastructure.Datamodels
{
    public class Flight
    {
        public string FlightId { get; set; } = string.Empty;
        public string Departure { get; set; } = string.Empty;
        public string Arrival { get; set; } = string.Empty;
        public DateTime FlightDate { get; set; } = DateTime.MinValue;

        public List<Passenger> Passengers { get; set; } = [];
    }
}
