using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Application.Dtos.Response
{
    public class DailyFlightPassengersDto
    {
        public DateOnly Date { get; set; }
        public List<FlightPassengersDto> Flights { get; set; } = new();
    }
}
