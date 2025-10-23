using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace VExam.Infrastructure.Proxies.Dtos
{
    public class VuelingBaggageDto
    {
        [JsonPropertyName("baggageId")]
        public string? BaggageId { get; set; }

        [JsonPropertyName("passengerId")]
        public string? PassengerId { get; set; }

        [JsonPropertyName("weight")]
        public decimal Weight { get; set; }

        [JsonPropertyName("type")]
        public string? Type { get; set; }
    }
}
