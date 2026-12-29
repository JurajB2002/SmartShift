
using SmartShift.Data;
using SmartShift.Services.ShiftDto;
using SmartShift.Services.ShiftInterface;
using SmartShift.Models;
using Microsoft.EntityFrameworkCore;
using SmartShift.Services.ShiftResult;
using SmartShift.Services.CommonDtos;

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
                ShiftEntries = shift.EmployeeIds.Select(employeeId => new ShiftEntry
                {
                    EmployeeId = employeeId
                }).ToList(),

                StartTime = shift.StartTime,
                EndTime = shift.EndTime,
                ShiftType = shift.ShiftType,
                Status = shift.Status
            };

            _db.Shifts.Add(newShift);
            await _db.SaveChangesAsync();

            return new ShiftOperationResult
            {
                Message = "Successfully created a shift.",
                Id = newShift.Id,
                Status = ShiftOperationStatus.None
            };
        }

        public async Task<ShiftOperationResult> DeleteShift(int id)
        {
            var shiftToDelete = await _db.Shifts
                .FirstOrDefaultAsync(s => s.Id == id);

            if (shiftToDelete == null)
            {
                return new ShiftOperationResult
                {
                    Message = "There is no shift to delete.",
                    Status = ShiftOperationStatus.NotFound
                };
            }

            _db.Shifts.Remove(shiftToDelete);
            await _db.SaveChangesAsync();

            return new ShiftOperationResult
            {
                Message = "Successfully deleted the shift.",
                Status = ShiftOperationStatus.None
            };
        }

        public async Task<PageResultShift> GetAllShifts(int currentPage, int pageSize, int? employeeId, string? shiftType, string? status, DateTime? startDate, DateTime? endDate)
        {
            if (currentPage < 1)
                currentPage = 1;

            if (pageSize < 1)
                pageSize = 10;

            if (pageSize > 100)
                pageSize = 100;

            var query = _db.Shifts
                .AsNoTracking()
                .AsQueryable();

            var totalShifts = await query.CountAsync();

            var totalPages = (int)Math.Ceiling(
                totalShifts / (double)pageSize);

            var shifts = await query
                .Include(s => s.ShiftEntries)
                    .ThenInclude(se => se.Employee)
                .OrderBy(s => s.StartTime)
                .ThenBy(s => s.Id)
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PageResultShift
            {
                CurrentPage = currentPage,
                Totalpage = totalPages,
                PageSize = pageSize,
                Totalcount = totalShifts,
                Items = shifts
            };
        }

        public async Task<Shift?> GetShiftById(int id)
        {
            return await _db.Shifts
                .AsNoTracking()
                .Include(s => s.ShiftEntries)
                    .ThenInclude(se => se.Employee)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<ShiftOperationResult> UpdateShift(int id, ShiftDtos shift)
        {
            var shiftToUpdate = await _db.Shifts
                .Include(s => s.ShiftEntries)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (shiftToUpdate == null)
            {
                return new ShiftOperationResult
                {
                    Message = "There is no shift to update.",
                    Status = ShiftOperationStatus.NotFound
                };
            }

            var isShiftValid = IsShiftDurationValid(shift);

            if (isShiftValid.Status != ShiftOperationStatus.None)
                return isShiftValid;

            var isEmployeeAvailable = await IsEmployeeAvailable(shift, id);

            if (isEmployeeAvailable.Status != ShiftOperationStatus.None)
                return isEmployeeAvailable;

            var newShiftEntries = shift.EmployeeIds.Select(employeeId =>
                new ShiftEntry
                {
                    EmployeeId = employeeId,
                    ShiftId = shiftToUpdate.Id
                }).ToList();

            _db.ShiftEntries.RemoveRange(shiftToUpdate.ShiftEntries);

            shiftToUpdate.ShiftEntries = newShiftEntries;
            shiftToUpdate.StartTime = shift.StartTime;
            shiftToUpdate.EndTime = shift.EndTime;
            shiftToUpdate.ShiftType = shift.ShiftType;
            shiftToUpdate.Status = shift.Status;

            await _db.SaveChangesAsync();

            return new ShiftOperationResult
            {
                Message = "Shift successfully updated.",
                Id = shiftToUpdate.Id,
                Status = ShiftOperationStatus.None
            };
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
                throw new InvalidOperationException(
                    "User is not linked to an employee.");

            var shifts = await _db.Shifts
                .AsNoTracking()
                .Where(s => s.ShiftEntries.Any(
                    se => se.EmployeeId == user.EmployeeId))
                .Include(s => s.ShiftEntries)
                    .ThenInclude(se => se.Employee)
                .OrderBy(s => s.StartTime)
                .ThenBy(s => s.Id)
                .ToListAsync();

            return shifts;
        }

        // Helper methods

        private async Task<ShiftOperationResult> IsEmployeeAvailable(
            ShiftDtos shift,
            int? excludeShiftId = null)
        {
            if (shift.EmployeeIds == null || !shift.EmployeeIds.Any())
            {
                return new ShiftOperationResult
                {
                    Message = "At least one employee must be assigned to the shift.",
                    Status = ShiftOperationStatus.Validation
                };
            }

            if (shift.EmployeeIds.Count != shift.EmployeeIds.Distinct().Count())
            {
                return new ShiftOperationResult
                {
                    Message = "Duplicate employee IDs found in the shift.",
                    Status = ShiftOperationStatus.Validation
                };
            }

            var startDate = DateOnly.FromDateTime(shift.StartTime);
            var endDate = DateOnly.FromDateTime(shift.EndTime);

            foreach (var employeeId in shift.EmployeeIds)
            {
                var employee = await _db.Employees
                    .FirstOrDefaultAsync(e => e.Id == employeeId);

                if (employee == null)
                {
                    return new ShiftOperationResult
                    {
                        Message = $"Employee with ID {employeeId} does not exist.",
                        Status = ShiftOperationStatus.NotFound
                    };
                }

                if (!employee.IsActive)
                {
                    return new ShiftOperationResult
                    {
                        Message = $"Employee with ID {employeeId} is not active.",
                        Status = ShiftOperationStatus.Conflict
                    };
                }

                var isUnavailable = await _db.Availabilities
                    .AnyAsync(a =>
                        a.EmployeeId == employeeId &&
                        a.Date >= startDate &&
                        a.Date <= endDate);

                if (isUnavailable)
                {
                    return new ShiftOperationResult
                    {
                        Message = $"Employee with ID {employeeId} is unavailable.",
                        Status = ShiftOperationStatus.Conflict
                    };
                }

                var hasOverlappingShift = await _db.Shifts
                    .AnyAsync(s =>
                        s.ShiftEntries.Any(se => se.EmployeeId == employeeId) &&
                        (!excludeShiftId.HasValue ||
                         s.Id != excludeShiftId.Value) &&
                        s.StartTime < shift.EndTime &&
                        s.EndTime > shift.StartTime);

                if (hasOverlappingShift)
                {
                    return new ShiftOperationResult
                    {
                        Message = $"Employee with ID {employeeId} has overlapping shifts.",
                        Status = ShiftOperationStatus.Conflict
                    };
                }
            }

            return new ShiftOperationResult
            {
                Message = "All employees are available.",
                Status = ShiftOperationStatus.None
            };
        }

        private ShiftOperationResult IsShiftDurationValid(ShiftDtos shift)
        {
            if (shift.EndTime <= shift.StartTime)
            {
                return new ShiftOperationResult
                {
                    Message = "Shift end time must be after start time.",
                    Status = ShiftOperationStatus.Validation
                };
            }

            var duration = shift.EndTime - shift.StartTime;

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
