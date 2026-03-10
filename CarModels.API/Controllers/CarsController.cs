using CarModels.Application.Makes;
using CarModels.Application.VehicleTypes;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CarModels.API.Controllers
{
    [Route("api/cars")]
    [ApiController]
    public class CarsController : BaseController
    {
        public CarsController(IMediator mediator) : base(mediator)
        {
        }

        [HttpGet("get-all-makes")]
        [ProducesResponseType(typeof(IEnumerable<GetAllMakesDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllMakes()
        {
            var result = await Mediator.Send(new GetAllMakesQuery());
            return FromResult(result);
        }

        [HttpGet("vehicletypes/{makeId}")]
        [ProducesResponseType(typeof(IEnumerable<GetVehicleTypesByMakeIdDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetVehicleTypes(
            [FromRoute] int makeId)
        {
            var query = new GetVehicleTypesByMakeIdQuery { MakeId = makeId };
            var result = await Mediator.Send(query);
            return FromResult(result);
        }

        [HttpGet("get-car-models")]
        [ProducesResponseType(typeof(IEnumerable<GetModelsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetModels(
            [FromQuery] GetModelsQuery query)
        {
            var result = await Mediator.Send(query);
            return FromResult(result);
        }
    }
}
