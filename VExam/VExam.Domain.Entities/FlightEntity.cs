using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Domain.Entities
{
    public class FlightEntity
    {
        public string FlightId { get; set; } = string.Empty;
        public string Departure { get; set; } = string.Empty;
        public string Arrival { get; set; } = string.Empty;
        public DateTime FlightDate { get; set; } = DateTime.MinValue;

        public List<PassengerEntity> Passengers { get; set; } = [];
    }
}
