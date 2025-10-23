using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Infrastructure.Datamodels
{
    internal class Baggage
    {
            public string baggageId { get; set; }
            public string passengerId { get; set; }
            public float weight { get; set; }
            public string type { get; set; }
    }
}
