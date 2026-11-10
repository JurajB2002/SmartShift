
using SmartShift.Data;
using SmartShift.Services.ShiftDto;
using SmartShift.Services.ShiftInterface;
using SmartShift.Models;
using Microsoft.EntityFrameworkCore;

namespace SmartShift.Services
{
    public class ShiftService : IShiftInterface
    {
        private readonly AppDbContext _db;

        public ShiftService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> CreateShift(ShiftDtos shift)
        {
            var isEmployeeAvailable = await IsEmployeeAvailable(shift);

            if (!isEmployeeAvailable)
                return false;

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

            return true;
        }

        public async Task<bool> DeleteShift(int id)
        {
            var shiftToDelete = await _db.Shifts
                .FirstOrDefaultAsync(s => s.Id == id);

            if (shiftToDelete == null)
                return false;

            _db.Shifts.Remove(shiftToDelete);
            await _db.SaveChangesAsync();

            return true;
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

        public async Task<bool> UpdateShift(int id, ShiftDtos shift)
        {
            var shiftToUpdate = await _db.Shifts
                .FirstOrDefaultAsync(s => s.Id == id);

            if (shiftToUpdate == null)
                return false;

            var isEmployeeAvailable = await IsEmployeeAvailable(shift, id);

            if (!isEmployeeAvailable)
                return false;

            shiftToUpdate.EmployeeId = shift.EmployeeId;
            shiftToUpdate.StartTime = shift.StartTime;
            shiftToUpdate.EndTime = shift.EndTime;
            shiftToUpdate.ShiftType = shift.ShiftType;
            shiftToUpdate.Status = shift.Status;

            await _db.SaveChangesAsync();

            return true;
        }

        private async Task<bool> IsEmployeeAvailable(
            ShiftDtos shift,
            int? excludeShiftId = null)
        {
            // Check whether employee exists and is active
            var employeeExistsAndActive = await _db.Employees
                .AnyAsync(e =>
                    e.Id == shift.EmployeeId &&
                    e.IsActive);

            if (!employeeExistsAndActive)
                return false;

            // Check employee availability
            var startDate = DateOnly.FromDateTime(shift.StartTime);
            var endDate = DateOnly.FromDateTime(shift.EndTime);

            var isUnavailable = await _db.Availabilities
                .AnyAsync(a =>
                    a.EmployeeId == shift.EmployeeId &&
                    a.Date >= startDate &&
                    a.Date <= endDate);

            if (isUnavailable)
                return false;

            // Check overlapping shifts
            var hasOverlappingShift = await _db.Shifts
                .AnyAsync(s =>
                    s.EmployeeId == shift.EmployeeId &&
                    (!excludeShiftId.HasValue || s.Id != excludeShiftId.Value) &&
                    s.StartTime < shift.EndTime &&
                    s.EndTime > shift.StartTime);

            if (hasOverlappingShift)
                return false;

            return true;
        }
    }
}
