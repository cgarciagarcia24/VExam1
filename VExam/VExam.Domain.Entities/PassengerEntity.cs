using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Domain.Entities
{
    public class PassengerEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string FlightId { get; set; } = string.Empty;
        public string PassengerId { get; set; } = string.Empty;
        public decimal Weight { get; set; } = 0;

        public List<BaggageEntity> Baggages { get; set; } = [];

        public bool HasHandBag() => Baggages?.Any(b => b.Weight <= 10m) ?? false;
    }
}
