using Microsoft.AspNetCore.Mvc;
using VExam.Application.Contracts;
using VExam.Application.Dtos.Response;

namespace VExam.Api.Controllers
{
    [ApiController]
    [Route("api/vueling")]
    public class VuelingController(IFlightService flightService, IPassengerService passengerService) : ControllerBase
    {
        private readonly IFlightService _flightService = flightService;
        private readonly IPassengerService _passengerService = passengerService;

        [HttpGet("passengers-by-flight")]
        public async Task<IActionResult> GetPassengersByFlight(CancellationToken cancellationToken)
        {
            var flightsResult = await _flightService.GetFlights(cancellationToken);
            if (flightsResult.HasErrors) return BadRequest(flightsResult.Errors);

            var response = new Dictionary<string, List<FlightPassengersDto>>();

            foreach (var f in flightsResult.Result!)
            {
                // Call service that returns List<PassengerHandbagDto>
                var passengersResult = await _flightService.GetPassengersWithHandBagAsync(f.FlightId, cancellationToken);
                if (passengersResult.HasErrors) return BadRequest(passengersResult.Errors);

                var dto = new FlightPassengersDto
                {
                    FlightId = f.FlightId,
                    Departure = f.Departure,
                    Passengers = passengersResult.Result!
                };

                var dateKey = f.FlightDate.Date.ToString("yyyy-MM-dd");
                if (!response.ContainsKey(dateKey)) response[dateKey] = new List<FlightPassengersDto>();
                response[dateKey].Add(dto);
            }

            return Ok(response);
        }

        [HttpGet("totals-by-flight")]
        public async Task<IActionResult> GetTotalsByFlight(CancellationToken cancellationToken)
        {
            var result = await _flightService.GetTotalsPerFlightAsync(cancellationToken);
            if (result.HasErrors) return BadRequest(result.Errors);
            return Ok(result.Result);
        }

        [HttpGet("average-weight-by-flight")]
        public async Task<IActionResult> GetAverageWeightByFlight(CancellationToken cancellationToken)
        {
            var result = await _flightService.GetAverageWeightPerFlightAsync(cancellationToken);
            if (result.HasErrors) return BadRequest(result.Errors);
            return Ok(result.Result);
        }
    }
}
