using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Application.Dtos.Request
{
    public class BaggageCreateDto
    {
        public string BaggageId { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public string Type { get; set; } = string.Empty;
    }
}
