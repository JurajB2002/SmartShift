using Microsoft.EntityFrameworkCore;
using SmartShift.Data;
using SmartShift.Models;
using SmartShift.Services.PositionDto;
using SmartShift.Services.PositionServiceInterface;

namespace SmartShift.Services
{
    public class PositionServices : IPositionServiceInterface
    {
        private readonly AppDbContext _db;
        public PositionServices(AppDbContext db)
        {
            _db = db;
        }
        public async Task CreatePosition(CreatePositionDto position)
        {
            Position newPosition = new Position()
            {
                Name = position.Name,
                Description = position.Description
            };
            _db.Positions.Add(newPosition);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> DeletePosition(int id)
        {
            var position = await _db.Positions.FirstOrDefaultAsync(p => p.Id == id);
            if (position != null)
            {
                _db.Positions.Remove(position);
                await _db.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<List<Position>> GetAllPositions()
        {
            return await _db.Positions.ToListAsync();

        }



        public async Task<Position> GetPositionById(int id)
        {
            return await _db.Positions.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> UpdatePosition(int id, UpdatePositionDto position)
        {
            var existingPosition = await _db.Positions.FirstOrDefaultAsync(p => p.Id == id);
            if (existingPosition == null)
            {
                return false;
            }
            existingPosition.Name = position.Name;
            existingPosition.Description = position.Description;
            await _db.SaveChangesAsync();
            return true;

        }
    }
}
