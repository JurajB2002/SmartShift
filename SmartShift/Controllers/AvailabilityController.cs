using Microsoft.AspNetCore.Mvc;
using SmartShift.Services.AvailabilityDto;
using SmartShift.Services.AvailabilityServiceInterface;

namespace SmartShift.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AvailabilityController : ControllerBase
    {
        private readonly IAvailabilityInterface _availabilityService;
        public AvailabilityController(IAvailabilityInterface availabilityService)
        {
            _availabilityService = availabilityService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAvailabilitys()
        {
            var availabilitys = await _availabilityService.GetAllAvailabilities();
            return Ok(availabilitys);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAvailabilityById(int id)
        {
            var availability = await _availabilityService.GetAvailabilityById(id);
            if (availability == null)
            {
                return NotFound();
            }
            return Ok(availability);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAvailability([FromBody] AvailabilitysDto availability)
        {
            await _availabilityService.CreateAvailability(availability);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAvailability(int id, [FromBody] AvailabilitysDto availability)
        {
            var result = await _availabilityService.UpdateAvailability(id, availability);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAvailability(int id)
        {
            var result = await _availabilityService.DeleteAvailability(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
