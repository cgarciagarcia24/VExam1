using Microsoft.AspNetCore.Mvc;
using VExam.Application.Contracts;
using VExam.Domain.Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VExam.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaggageController(IBaggageService baggageService) : BaseController
    {
        private readonly IBaggageService _baggageService = baggageService;

        // GET: api/<BaggageController>
        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var result = await _baggageService.GetBaggages(cancellationToken);

            if (result.HasErrors)
                return BadRequest(result.Errors);

            return Ok(result.Result);
        }

        // GET: api/Baggage/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id, CancellationToken cancellationToken)
        {
            var result = await _baggageService.GetBaggageById(id, cancellationToken);

            if (result.HasErrors || result.Result == null)
                return NotFound(result.Errors.Count > 0 ? result.Errors : null);

            return Ok(result.Result);
        }

        // POST: api/Baggage
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] BaggageEntity baggage, CancellationToken cancellationToken)
        {
            if (baggage == null)
                return BadRequest("Baggage cannot be null.");

            var result = await _baggageService.AddBaggage(baggage, cancellationToken);

            if (result.HasErrors || result.Result == null)
                return BadRequest(result.Errors);

            return CreatedAtAction(nameof(Get), new { id = result.Result.BaggageId }, result.Result);
        }

        // PUT: api/Baggage/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, [FromBody] BaggageEntity baggage, CancellationToken cancellationToken)
        {
            if (id != baggage.BaggageId)
                return BadRequest("ID mismatch.");

            var result = await _baggageService.UpdateBaggage(baggage, cancellationToken);

            if (result.HasErrors || result.Result == null)
                return NotFound(result.Errors.Count > 0 ? result.Errors : null);

            return Ok(result.Result);
        }

        // DELETE: api/Baggage/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
        {
            var result = await _baggageService.DeleteBaggage(id, cancellationToken);

            if (result.HasErrors || !result.Result)
                return NotFound(result.Errors.Count > 0 ? result.Errors : null);

            return Ok();
        }
    }
}
