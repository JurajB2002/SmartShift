
using Microsoft.AspNetCore.Mvc;
using SmartShift.Services.PositionDto;
using SmartShift.Services.PositionServiceInterface;
using SmartShift.Services.HelperMethodsResult;

namespace SmartShift.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PositionController : ControllerBase
    {
        private readonly IPositionServiceInterface _positionService;

        public PositionController(IPositionServiceInterface positionService)
        {
            _positionService = positionService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var positions = await _positionService.GetAllPositions();

            if (positions == null || positions.Count == 0)
            {
                return NotFound();
            }

            return Ok(positions);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPositionById(int id)
        {
            var position = await _positionService.GetPositionById(id);

            if (position == null)
            {
                return NotFound();
            }

            return Ok(position);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePosition(
            [FromBody] CreatePositionDto positionDto)
        {
            var response = await _positionService.CreatePosition(positionDto);

            if (response.Result == PositionOperationStatus.NotFound)
            {
                return NotFound(response.Message);
            }

            if (response.Result == PositionOperationStatus.Validation)
            {
                return BadRequest(response.Message);
            }

            if (response.Result == PositionOperationStatus.Conflict)
            {
                return Conflict(response.Message);
            }

            if (response.Result == PositionOperationStatus.None)
            {
                return Ok(response.Message);
            }

            return StatusCode(500, "Unexpected position operation result");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePosition(
            int id,
            [FromBody] UpdatePositionDto positionDto)
        {
            var response = await _positionService.UpdatePosition(id, positionDto);

            if (response.Result == PositionOperationStatus.None)
            {
                return NoContent();
            }

            if (response.Result == PositionOperationStatus.NotFound)
            {
                return NotFound(response.Message);
            }

            if (response.Result == PositionOperationStatus.Validation)
            {
                return BadRequest(response.Message);
            }

            if (response.Result == PositionOperationStatus.Conflict)
            {
                return Conflict(response.Message);
            }

            return StatusCode(500, "Unexpected position operation result");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePosition(int id)
        {
            var response = await _positionService.DeletePosition(id);

            if (response.Result == PositionOperationStatus.None)
            {
                return NoContent();
            }

            if (response.Result == PositionOperationStatus.NotFound)
            {
                return NotFound(response.Message);
            }

            if (response.Result == PositionOperationStatus.Conflict)
            {
                return Conflict(response.Message);
            }

            return StatusCode(500, "Unexpected position operation result");
        }
    }
}
