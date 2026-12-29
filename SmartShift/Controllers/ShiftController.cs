using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartShift.Services.ShiftDto;
using SmartShift.Services.ShiftInterface;
using SmartShift.Services.ShiftResult;
using System.Security.Claims;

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
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllShifts([FromQuery] int currentPage = 1, [FromQuery]int pageSize = 10, [FromQuery] int employeeId = 0, [FromQuery] string? shiftType = null, [FromQuery] string? status = null, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)

        {
            var shifts = await shiftInterface.GetAllShifts(currentPage, pageSize);
            return Ok(shifts);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetShiftById(int id)
        {
            var shift = await shiftInterface.GetShiftById(id);
            if (shift == null)
            {
                return NotFound();
            }
            return Ok(shift);
        }

        [HttpPost]
        public async Task<IActionResult> CreateShift([FromBody] ShiftDtos shift)
        {

            var response = await shiftInterface.CreateShift(shift);

            if (response.Status == ShiftOperationStatus.NotFound)
            {
                return NotFound(response.Message);
            }
            if (response.Status == ShiftOperationStatus.Validation)
            {
                return BadRequest(response.Message);
            }

            if (response.Status == ShiftOperationStatus.Conflict)
            {
                return Conflict(response.Message);
            }

            if (response.Status == ShiftOperationStatus.None)
            {
                return CreatedAtAction(nameof(GetShiftById), new { id = response.Id }, new { message = response.Message, Id = response.Id });
            }

            return StatusCode(500, "Unexpected shift operation result");

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShift(int id, [FromBody] ShiftDtos shift)
        {
            var response = await shiftInterface.UpdateShift(id, shift);


            if (response.Status == ShiftOperationStatus.None)
            {
                return NoContent();
            }

            if (response.Status == ShiftOperationStatus.NotFound)
            {
                return NotFound(response.Message);
            }

            if (response.Status == ShiftOperationStatus.Validation)
            {
                return BadRequest(response.Message);
            }

            if (response.Status == ShiftOperationStatus.Conflict)
            {
                return Conflict(response.Message);
            }
            return StatusCode(500, "Unexpected shift operation result");

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShift(int id)
        {
            var response = await shiftInterface.DeleteShift(id);

            if (response.Status == ShiftOperationStatus.None)
            {
                return NoContent();
            }
            if (response.Status == ShiftOperationStatus.NotFound)
            {
                return NotFound(response.Message);
            }
            return StatusCode(500, "Unexpected shift operation result");

        }
        [Authorize(Roles = "Employee")]
        [HttpGet("my-shifts")]
        public async Task<IActionResult> GetMyShifts()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized();

            if (!int.TryParse(userIdClaim.Value, out int userId))
                return Unauthorized();

            var shifts = await shiftInterface.GetMyShifts(userId);

            return Ok(shifts);
        }



    }
}
