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

        public async Task CreateShift(ShiftDtos shift)
        {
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
        }

        public async Task<bool> DeleteShift(int id)
        {
            var shiftToDelete = await _db.Shifts.FirstOrDefaultAsync(s => s.Id == id);
            if (shiftToDelete != null)
            {
                _db.Shifts.Remove(shiftToDelete);
                await _db.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<List<Shift>> GetAllShifts()
        {
            return await _db.Shifts.ToListAsync();
        }
        

        public async Task<Shift> GetShiftById(int id)
        {
            return await _db.Shifts.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<bool> UpdateShift(int id, ShiftDtos shift)
        {
            var shiftToUpdate = await _db.Shifts.FirstOrDefaultAsync(s => s.Id == id);
            if (shiftToUpdate != null)
            {
                shiftToUpdate.EmployeeId = shift.EmployeeId;
                shiftToUpdate.StartTime = shift.StartTime;
                shiftToUpdate.EndTime = shift.EndTime;
                shiftToUpdate.ShiftType = shift.ShiftType;
                shiftToUpdate.Status = shift.Status;
                await _db.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
