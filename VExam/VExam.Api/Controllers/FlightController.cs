using Microsoft.AspNetCore.Mvc;
using VExam.Application.Contracts;
using VExam.Domain.Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VExam.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlightController(IFlightService flightService) : BaseController
    {
        private readonly IFlightService _flightService = flightService;

        // GET: api/<FlightController>
        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var result = await _flightService.GetFlights(cancellationToken);

            if (result.HasErrors)
                return BadRequest(result.Errors);

            return Ok(result.Result);
        }

        // GET: api/Flight/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id, CancellationToken cancellationToken)
        {
            var result = await _flightService.GetFlightById(id, cancellationToken);

            if (result.HasErrors || result.Result == null)
                return NotFound(result.Errors.Count > 0 ? result.Errors : null);

            return Ok(result.Result);
        }

        // POST: api/Flight
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] FlightEntity flight, CancellationToken cancellationToken)
        {
            if (flight == null)
                return BadRequest("Flight cannot be null.");

            var result = await _flightService.AddFlight(flight, cancellationToken);

            if (result.HasErrors || result.Result == null)
                return BadRequest(result.Errors);

            return CreatedAtAction(nameof(Get), new { id = result.Result.FlightId }, result.Result);
        }

        // PUT: api/Flight/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, [FromBody] FlightEntity flight, CancellationToken cancellationToken)
        {
            if (id != flight.FlightId)
                return BadRequest("ID mismatch.");

            var result = await _flightService.UpdateFlight(flight, cancellationToken);

            if (result.HasErrors || result.Result == null)
                return NotFound(result.Errors.Count > 0 ? result.Errors : null);

            return Ok(result.Result);
        }

        // DELETE: api/Flight/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
        {
            var result = await _flightService.DeleteFlight(id, cancellationToken);

            if (result.HasErrors || !result.Result)
                return NotFound(result.Errors.Count > 0 ? result.Errors : null);

            return Ok();
        }
    }
}
