using CSharpFunctionalExtensions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CarModels.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class BaseController(IMediator mediator) : ControllerBase
    {
        protected IMediator Mediator { get; } = mediator;

        protected IActionResult FromResult<T>(Result<T> result)
        {
            if (result.IsFailure)
                return BadRequest(new { Error = result.Error });

            return Ok(result.Value);
        }

        protected IActionResult FromResult(Result result)
        {
            if (result.IsFailure)
                return BadRequest(new { Error = result.Error });

            return Ok();
        }
    }

}
