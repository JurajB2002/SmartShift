using Microsoft.AspNetCore.Mvc;
using SmartShift.Services.ShiftDto;
using SmartShift.Services.ShiftInterface;
using SmartShift.Services.ShiftResult;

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
    }
}
