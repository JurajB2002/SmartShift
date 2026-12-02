
using Microsoft.AspNetCore.Mvc;
using SmartShift.Services.AvailabilityDto;
using SmartShift.Services.AvailabilityServiceInterface;
using SmartShift.Services.HelperMethodsResult;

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
        public async Task<IActionResult> CreateAvailability(
            [FromBody] AvailabilitysDto availability)
        {
            var response = await _availabilityService.CreateAvailability(availability);

            if (response.Status == AvailabilityOperationStatus.NotFound)
            {
                return NotFound(response.Message);
            }

            if (response.Status == AvailabilityOperationStatus.Validation)
            {
                return BadRequest(response.Message);
            }

            if (response.Status == AvailabilityOperationStatus.Conflict)
            {
                return Conflict(response.Message);
            }

            if (response.Status == AvailabilityOperationStatus.None)
            {
                return Ok(response.Message);
            }

            return StatusCode(500, "Unexpected availability operation result");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAvailability(
            int id,
            [FromBody] AvailabilitysDto availability)
        {
            var response = await _availabilityService.UpdateAvailability(id, availability);

            if (response.Status == AvailabilityOperationStatus.None)
            {
                return NoContent();
            }

            if (response.Status == AvailabilityOperationStatus.NotFound)
            {
                return NotFound(response.Message);
            }

            if (response.Status == AvailabilityOperationStatus.Validation)
            {
                return BadRequest(response.Message);
            }

            if (response.Status == AvailabilityOperationStatus.Conflict)
            {
                return Conflict(response.Message);
            }

            return StatusCode(500, "Unexpected availability operation result");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAvailability(int id)
        {
            var response = await _availabilityService.DeleteAvailability(id);

            if (response)
            {
                return NoContent();
            }

            if (!response)
            {
                return NotFound();
            }

            return StatusCode(500, "Unexpected availability operation result");
        }
    }
}
