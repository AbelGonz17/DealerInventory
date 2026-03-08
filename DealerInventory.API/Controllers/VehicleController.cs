using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DealerInventory.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehicleController:ControllerBase
    {
        private readonly IMediator _mediator;
        public VehicleController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Create(CreateVehicleDto dto)
        {
            var id =await _mediator.Send( new CreateVehicleCommand(dto));
            return CreatedAtAction(nameof(Create), new { id }, null);
        }
    }
}
