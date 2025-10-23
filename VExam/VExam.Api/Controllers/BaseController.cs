using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using VExam.XCutting;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VExam.Api.Controllers
{
    public abstract class BaseController : ControllerBase
    {
        protected async Task<IActionResult> ValidateAndExecute<TDto, TResult>(
            TDto dto,
            IValidator<TDto> validator,
            Func<Task<OperationResult<TResult>>> action,
            CancellationToken cancellationToken)
        {
            var validationResult = await validator.ValidateAsync(dto, cancellationToken);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => new
                {
                    Property = e.PropertyName,
                    Error = e.ErrorMessage
                }));
            }

            var result = await action();

            if (result.HasErrors)
                return BadRequest(result.Errors);

            return Ok(result.Result);
        }
    }
}
