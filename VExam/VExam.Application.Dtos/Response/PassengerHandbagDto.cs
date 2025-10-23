using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Application.Dtos.Response
{
    public class PassengerHandbagDto
    {
        public string PassengerId { get; set; }
        public string FlightId { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public decimal Weight { get; set; }
        public bool HaveHandBag { get; set; }
    }
}
