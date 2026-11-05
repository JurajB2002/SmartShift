using SmartShift.Models;
using SmartShift.Services.PositionDto;

namespace SmartShift.Services.PositionServiceInterface;

    public interface IPositionServiceInterface
    {
        public Task<List<Position>> GetAllPositions();
        public Task<Position> GetPositionById(int id);
        public Task CreatePosition(CreatePositionDto position);
        public Task<bool> UpdatePosition(int id, UpdatePositionDto position);
        public Task<bool> DeletePosition(int id);

}

