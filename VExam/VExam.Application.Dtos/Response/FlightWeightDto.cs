using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Application.Dtos.Response
{
    public class FlightWeightDto
    {
        public string FlightId { get; set; } = null!;
        public decimal TotalWeight { get; set; }
    }
}
