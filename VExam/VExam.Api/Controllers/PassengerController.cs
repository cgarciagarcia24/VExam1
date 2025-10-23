using Microsoft.AspNetCore.Mvc;
using VExam.Application.Contracts;
using VExam.Domain.Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VExam.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PassengerController(IPassengerService passengerService) : BaseController
    {
        private readonly IPassengerService _passengerService = passengerService;

        // GET: api/<PassengerController>
        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var result = await _passengerService.GetPassengers(cancellationToken);

            if (result.HasErrors)
                return BadRequest(result.Errors);

            return Ok(result.Result);
        }

        // GET: api/Passenger/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id, CancellationToken cancellationToken)
        {
            var result = await _passengerService.GetPassengerById(id, cancellationToken);

            if (result.HasErrors || result.Result == null)
                return NotFound(result.Errors.Count > 0 ? result.Errors : null);

            return Ok(result.Result);
        }

        // POST: api/Passenger
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PassengerEntity passenger, CancellationToken cancellationToken)
        {
            if (passenger == null)
                return BadRequest("Passenger cannot be null.");

            var result = await _passengerService.AddPassenger(passenger, cancellationToken);

            if (result.HasErrors || result.Result == null)
                return BadRequest(result.Errors);

            return CreatedAtAction(nameof(Get), new { id = result.Result.PassengerId }, result.Result);
        }

        // PUT: api/Passenger/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, [FromBody] PassengerEntity passenger, CancellationToken cancellationToken)
        {
            if (id != passenger.PassengerId)
                return BadRequest("ID mismatch.");

            var result = await _passengerService.UpdatePassenger(passenger, cancellationToken);

            if (result.HasErrors || result.Result == null)
                return NotFound(result.Errors.Count > 0 ? result.Errors : null);

            return Ok(result.Result);
        }

        // DELETE: api/Passenger/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
        {
            var result = await _passengerService.DeletePassenger(id, cancellationToken);

            if (result.HasErrors || !result.Result)
                return NotFound(result.Errors.Count > 0 ? result.Errors : null);

            return Ok();
        }
    }
}
