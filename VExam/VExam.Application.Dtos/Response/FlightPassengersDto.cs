using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Application.Dtos.Response
{
    public class FlightPassengersDto
    {
        public string FlightId { get; set; } = null!;
        public string Departure { get; set; } = null!;
        public List<PassengerHandbagDto> Passengers { get; set; } = new();
    }
}
