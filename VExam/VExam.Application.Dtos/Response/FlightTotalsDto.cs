using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Application.Dtos.Response
{
    public class FlightTotalsDto
    {
        public string FlightId { get; set; } = null!;
        public DateTime FlightDate { get; set; }
        public int TotalPassengers { get; set; }
        public int TotalBaggages { get; set; }
    }
}
