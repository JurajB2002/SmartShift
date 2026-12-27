
using SmartShift.Data;
using SmartShift.Services.ShiftDto;
using SmartShift.Services.ShiftInterface;
using SmartShift.Models;
using Microsoft.EntityFrameworkCore;
using SmartShift.Services.ShiftResult;

namespace SmartShift.Services
{
    public class ShiftService : IShiftInterface
    {
        private readonly AppDbContext _db;

        public ShiftService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ShiftOperationResult> CreateShift(ShiftDtos shift)
        {


            var isShiftValid = IsShiftDurationValid(shift);


            if (isShiftValid.Status != ShiftOperationStatus.None)
                return isShiftValid;

            var isEmployeeAvailable = await IsEmployeeAvailable(shift);


            if (isEmployeeAvailable.Status != ShiftOperationStatus.None)
                return isEmployeeAvailable;



            var newShift = new Shift
            {
                EmployeeId = shift.EmployeeId,
                StartTime = shift.StartTime,
                EndTime = shift.EndTime,
                ShiftType = shift.ShiftType,
                Status = shift.Status
            };

            _db.Shifts.Add(newShift);
            await _db.SaveChangesAsync();

            return new ShiftOperationResult { Message = "Successfully created a shift.", Id = newShift.Id, Status= ShiftOperationStatus.None };
        }

        public async Task<ShiftOperationResult> DeleteShift(int id)
        {
            var shiftToDelete = await _db.Shifts
                .FirstOrDefaultAsync(s => s.Id == id);

            if (shiftToDelete == null)
                return new ShiftOperationResult { Message = "There is no shift to delete", Status = ShiftOperationStatus.NotFound };
            
            _db.Shifts.Remove(shiftToDelete);
            await _db.SaveChangesAsync();

            return new ShiftOperationResult {Message = "Successfully deleted the shift.", Status = ShiftOperationStatus.None };
        }

        public async Task<List<Shift>> GetAllShifts()
        {
            return await _db.Shifts
                .AsNoTracking()
                .Where(s => s.StartTime >= DateTime.UtcNow)
                .OrderBy(s => s.StartTime)
                .ToListAsync();
        }

        public async Task<Shift?> GetShiftById(int id)
        {
            return await _db.Shifts
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<ShiftOperationResult> UpdateShift(int id, ShiftDtos shift)
        {
            
            var shiftToUpdate = await _db.Shifts
                .FirstOrDefaultAsync(s => s.Id == id);

            if (shiftToUpdate == null)
                return new ShiftOperationResult {Message = "There is no shift to update", Status = ShiftOperationStatus.NotFound };


            var isShiftValid = IsShiftDurationValid(shift);


            if (isShiftValid.Status != ShiftOperationStatus.None)
                return isShiftValid;

            var isEmployeeAvailable = await IsEmployeeAvailable(shift, id);

            if (isEmployeeAvailable.Status != ShiftOperationStatus.None)
                return isEmployeeAvailable;




            shiftToUpdate.EmployeeId = shift.EmployeeId;
            shiftToUpdate.StartTime = shift.StartTime;
            shiftToUpdate.EndTime = shift.EndTime;
            shiftToUpdate.ShiftType = shift.ShiftType;
            shiftToUpdate.Status = shift.Status;

            await _db.SaveChangesAsync();

            return new ShiftOperationResult { Message = "Shift successfully updated" , Status = ShiftOperationStatus.None };
        }

        public async Task<List<Shift>> GetMyShifts(int? userId)
        {
            if (userId == null || userId <= 0)
                throw new ArgumentException("Invalid User ID.", nameof(userId));

            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            if (user.EmployeeId == null)
                throw new InvalidOperationException("User is not linked to an employee.");

            var shifts = await _db.Shifts
                .Where(s => s.EmployeeId == user.EmployeeId)
                .OrderBy(s => s.StartTime)
                .ToListAsync();

            return shifts;

        }


        // Helper metode

        private async Task<ShiftOperationResult> IsEmployeeAvailable(
            ShiftDtos shift,
            int? excludeShiftId = null)
        {

            var employeeExists = await _db.Employees
                .AnyAsync(e =>
                    e.Id == shift.EmployeeId
                    );

            if (!employeeExists)
                return new ShiftOperationResult 
                { 
                     Message = "Employee does not exist.",
                     Status = ShiftOperationStatus.NotFound

                };

            var employeeIsActive = await _db.Employees
                .AnyAsync(e =>
                    e.Id == shift.EmployeeId &&
                    e.IsActive);

            if (!employeeIsActive)
                return new ShiftOperationResult 
                { 
                    Message = "Employee is not active.",
                    Status = ShiftOperationStatus.Conflict
                };


            var startDate = DateOnly.FromDateTime(shift.StartTime);
            var endDate = DateOnly.FromDateTime(shift.EndTime);

            var isUnavailable = await _db.Availabilities
                .AnyAsync(a =>
                    a.EmployeeId == shift.EmployeeId &&
                    a.Date >= startDate &&
                    a.Date <= endDate);

            if (isUnavailable)
                return new ShiftOperationResult { Message = "Employee is unavailable at that time", Status = ShiftOperationStatus.Conflict };


            var hasOverlappingShift = await _db.Shifts
                .AnyAsync(s =>
                    s.EmployeeId == shift.EmployeeId &&
                    (!excludeShiftId.HasValue || s.Id != excludeShiftId.Value) &&
                    s.StartTime < shift.EndTime &&
                    s.EndTime > shift.StartTime);

            if (hasOverlappingShift)
                return new ShiftOperationResult { Message = "Employee has overlapping shifts", Status = ShiftOperationStatus.Conflict };

            return new ShiftOperationResult { Message = "", Status = ShiftOperationStatus.None };
        }

        private ShiftOperationResult IsShiftDurationValid(ShiftDtos shift)
        {
            var duration = shift.EndTime - shift.StartTime;


            if (shift.EndTime <= shift.StartTime)
            {
                return new ShiftOperationResult
                {
              
                    Message = "Shift end time must be after start time.",
                    Status = ShiftOperationStatus.Validation
                };
            }

            if (duration.TotalHours < 4 || duration.TotalHours > 12)
            {
                return new ShiftOperationResult
                {
                  
                    Message = "Shift duration must be between 4 and 12 hours.",
                    Status = ShiftOperationStatus.Validation


                };

            }

            return new ShiftOperationResult
                {
                    Message = "Shift duration is valid.",
                    Status = ShiftOperationStatus.None
            };
        }
    }
}
