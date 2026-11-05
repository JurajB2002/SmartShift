using Microsoft.AspNetCore.Mvc;
using SmartShift.Services.PositionDto;
using SmartShift.Services.PositionServiceInterface;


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
        public async Task<IActionResult> CreatePosition([FromBody] CreatePositionDto positionDto)
        {

            try
            {
                await _positionService.CreatePosition(positionDto);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePosition(int id, [FromBody] UpdatePositionDto positionDto)
        {
            var response = await _positionService.UpdatePosition(id, positionDto);
            if (!response)
            {
                return NotFound();
            }
            return NoContent();

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePosition(int id)
        {
            var response = await _positionService.DeletePosition(id);
            if (!response)
            {
                return NotFound();
            }
            return NoContent();

        }
    }
}
