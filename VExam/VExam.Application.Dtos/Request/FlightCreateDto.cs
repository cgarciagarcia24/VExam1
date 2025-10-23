using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Application.Dtos.Request
{
    public class FlightCreateDto
    {
        public string FlightId { get; set; } = string.Empty;
        public string Departure { get; set; } = string.Empty;
        public string Arrival { get; set; } = string.Empty;
        public DateTime FlightDate { get; set; }

        public List<PassengerCreateDto> Passengers { get; set; } = new();
    }
}
