using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Infrastructure.Datamodels
{
    public class Passenger
    {
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string FlightId { get; set; } = string.Empty;
        public string PassengerId { get; set; } = string.Empty;
        public decimal Weight { get; set; } = 0;

        public Flight? Flight { get; set; }
        public List<Baggage> Baggages { get; set; } = [];
    }
}
