using SmartShift.Models;
using SmartShift.Services.HelperMethodsResult;
using SmartShift.Services.PositionDto;

namespace SmartShift.Services.PositionServiceInterface;

    public interface IPositionServiceInterface
    {
        public Task<List<Position>> GetAllPositions();
        public Task<Position> GetPositionById(int id);
        public Task<PositionoperationResult> CreatePosition(CreatePositionDto position);
        public Task<PositionoperationResult> UpdatePosition(int id, UpdatePositionDto position);
        public Task<PositionoperationResult> DeletePosition(int id);

}

