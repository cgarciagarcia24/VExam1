using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Domain.Entities
{
    public class BaggageEntity
    {
        public string BaggageId { get; set; } = string.Empty;
        public string PassengerId { get; set; } = string.Empty;
        public decimal Weight { get; set; } = 0;
        public string Type { get; set; } = string.Empty;

        public PassengerEntity? Passenger { get; set; }
    }
}
