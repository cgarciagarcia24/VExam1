using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Application.Dtos.Response
{
    public class PassengerFlightDto
    {
        public string PassengerId { get; set; } = string.Empty;  // unique passenger ID
        public string FlightId { get; set; } = string.Empty;     // flight they belong to
        public string Name { get; set; } = string.Empty;         // first name
        public string Surname { get; set; } = string.Empty;      // last name
        public decimal Weight { get; set; }                      // passenger body weight
        public bool HaveHandBag { get; set; }                   // true if any baggage <= 10kg
    }
}
