using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Infrastructure.Datamodels
{
    public class Passenger
    {
            public string name { get; set; }
            public string surname { get; set; }
            public string flightId { get; set; }
            public string passengerId { get; set; }
            public float weight { get; set; }
    }
}
