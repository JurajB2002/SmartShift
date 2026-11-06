using Microsoft.AspNetCore.Mvc;
using SmartShift.Services.ShiftDto;
using SmartShift.Services.ShiftInterface;

namespace SmartShift.Controllers
{

    [Route("api/[controller]")]
    public class ShiftController : ControllerBase
    {
        private readonly IShiftInterface shiftInterface;
        public ShiftController(IShiftInterface shiftInterface)
        {
            this.shiftInterface = shiftInterface;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllShifts()
        {
            try
            {
                var shifts = await shiftInterface.GetAllShifts();
                return Ok(shifts);

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");

            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetShiftById(int id)
        {
            try
            {
                var shift = await shiftInterface.GetShiftById(id);
                if (shift == null)
                {
                    return NotFound();
                }
                return Ok(shift);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateShift([FromBody] ShiftDtos shift)
        {
            try
            {
                await shiftInterface.CreateShift(shift);
                return Ok();

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");

            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShift(int id, [FromBody] ShiftDtos shift)
        {
            var response = await shiftInterface.UpdateShift(id, shift);
            if (response != null)
            {
                return NoContent();

            }
            else
            {
                return NotFound();

            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShift(int id)
        {
            var response = await shiftInterface.DeleteShift(id);
            if (response)
            {
                return NoContent();
            }
            else
            {
                return NotFound();
            }
        }
    }
}
