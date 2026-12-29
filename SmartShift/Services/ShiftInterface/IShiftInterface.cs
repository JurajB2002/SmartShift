using SmartShift.Models;
using SmartShift.Services.CommonDtos;
using SmartShift.Services.ShiftDto;
using SmartShift.Services.ShiftResult;

namespace SmartShift.Services.ShiftInterface
{
    public interface IShiftInterface
    {
        public Task<PageResultShift> GetAllShifts(int currentPage, int pageSize, int? employeeId, string? shiftType, string? status, DateTime? startDate, DateTime? endDate);
        public Task<Shift> GetShiftById(int id);
        public Task<ShiftOperationResult> CreateShift(ShiftDtos shift);
        public Task<ShiftOperationResult> UpdateShift(int id, ShiftDtos shift);
        public Task<ShiftOperationResult> DeleteShift(int id);
        public Task<List<Shift>> GetMyShifts(int? userId);

    }
}
