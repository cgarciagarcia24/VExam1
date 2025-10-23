using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace VExam.Infrastructure.Proxies.Dtos
{
    public class VuelingFlightDto
    {
        [JsonPropertyName("flightId")]
        public string FlightId { get; set; } = string.Empty;

        [JsonPropertyName("departure")]
        public string Departure { get; set; } = string.Empty;

        [JsonPropertyName("arrival")]
        public string Arrival { get; set; } = string.Empty;

        [JsonPropertyName("flightDate")]
        public DateTime FlightDate { get; set; }
    }
}
