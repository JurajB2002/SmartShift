using SmartShift.Models;

using SmartShift.Services.ShiftDto;

namespace SmartShift.Services.ShiftInterface
{
    public interface IShiftInterface
    {
        public Task<List<Shift>> GetAllShifts();
        public Task<Shift> GetShiftById(int id);
        public Task<bool> CreateShift(ShiftDtos shift);
        public Task<bool> UpdateShift(int id, ShiftDtos shift);
        public Task<bool> DeleteShift(int id);

    }
}
