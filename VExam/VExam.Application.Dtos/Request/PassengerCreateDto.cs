using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Application.Dtos.Request
{
    public class PassengerCreateDto
    {
        public string PassengerId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public List<BaggageCreateDto> Baggages { get; set; } = new();
    }
}
