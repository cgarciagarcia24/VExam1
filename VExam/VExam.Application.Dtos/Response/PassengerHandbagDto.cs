using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VExam.Application.Dtos.Response
{
    public class PassengerHandbagDto
    {
        public string Name { get; set; } = null!;
        public string Surname { get; set; } = null!;
        public bool HaveHandBag { get; set; }
    }
}
