using SmartShift.Models;
using SmartShift.Services.HelperMethodsResult;
using SmartShift.Services.PositionDto;

namespace SmartShift.Services.PositionServiceInterface;

    public interface IPositionServiceInterface
    {
        public Task<List<Position>> GetAllPositions();
        public Task<Position> GetPositionById(int id);
        public Task<PositionOperationResult> CreatePosition(CreatePositionDto position);
        public Task<PositionOperationResult> UpdatePosition(int id, UpdatePositionDto position);
        public Task<PositionOperationResult> DeletePosition(int id);

}

