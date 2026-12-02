using Microsoft.EntityFrameworkCore;
using SmartShift.Data;
using SmartShift.Models;
using SmartShift.Services.HelperMethodsResult;
using SmartShift.Services.PositionDto;
using SmartShift.Services.PositionServiceInterface;
using System.Reflection.Metadata.Ecma335;

namespace SmartShift.Services
{
    public class PositionServices : IPositionServiceInterface
    {
        private readonly AppDbContext _db;
        public PositionServices(AppDbContext db)
        {
            _db = db;
        }
        public async Task<PositionOperationResult> CreatePosition(CreatePositionDto position)
        {
            var isPositionNameUnique = await IsPositionNameUnique(position.Name, null);
            if (isPositionNameUnique.Result != PositionOperationStatus.None)
            {
                return isPositionNameUnique;
            }
            Position newPosition = new Position()
            {
                Name = position.Name,
                Description = position.Description
            };
            _db.Positions.Add(newPosition);
            await _db.SaveChangesAsync();
            return new PositionOperationResult
            {
                Result = PositionOperationStatus.None,
                Message = "Position created successfully."
            };
        }

        public async Task<PositionOperationResult> DeletePosition(int id)
        {
            var isInUseResult = await IsPositionInUse(id);
            if (isInUseResult.Result == PositionOperationStatus.Conflict)
            {
                return isInUseResult;
            }

            var position = await _db.Positions.FirstOrDefaultAsync(p => p.Id == id);
            if (position != null)
            {
                _db.Positions.Remove(position);
                await _db.SaveChangesAsync();
                return new PositionOperationResult      
                {
                    Result = PositionOperationStatus.None,
                    Message = "Position deleted successfully."
                };
            }

            return new PositionOperationResult
            {
                Result = PositionOperationStatus.NotFound,
                Message = "Position not found."
            };

        }

        public async Task<List<Position>> GetAllPositions()
        {
            return await _db.Positions.ToListAsync();

        }



        public async Task<Position> GetPositionById(int id)
        {
            return await _db.Positions.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<PositionOperationResult> UpdatePosition(int id, UpdatePositionDto position)
        {
            
            var existingPosition = await _db.Positions.FirstOrDefaultAsync(p => p.Id == id);
            if (existingPosition == null)
            {
                return new PositionOperationResult { Message = "Position id doesn't exist", Result= PositionOperationStatus.NotFound };
            }
            var isPositionNameUnique = await IsPositionNameUnique(position.Name, id);
            if (isPositionNameUnique.Result != PositionOperationStatus.None)
            {
                return isPositionNameUnique;
            }
            existingPosition.Name = position.Name;
            existingPosition.Description = position.Description;
            await _db.SaveChangesAsync();
            return new PositionOperationResult { Result = PositionOperationStatus.None };

        }

        // Helper methods 
        private async Task<PositionOperationResult> IsPositionNameUnique(string Name, int? ExcludePositionId)
        {
            var existingPosition = await _db.Positions.FirstOrDefaultAsync(p => p.Name == Name);
            if (existingPosition != null)
            {
                  if (ExcludePositionId.HasValue && existingPosition.Id == ExcludePositionId.Value)
                {
                    return new PositionOperationResult
                    {
                        Result = PositionOperationStatus.None
                    };
                }
                else
                {
                    return new PositionOperationResult
                    {
                        Result = PositionOperationStatus.Conflict,
                        Message = "Position name already exists."
                    };
                }
            }

                
                return new PositionOperationResult
                {
                    Result = PositionOperationStatus.None
                };
            


        }
        private async Task<PositionOperationResult> IsPositionInUse(int positionId)
        {
            var isInUse = await _db.Employees.AnyAsync(e => e.PositionId == positionId);
            if (isInUse)
            {
                  return new PositionOperationResult
                {
                    Result = PositionOperationStatus.Conflict,
                    Message = "Position is in use by an employee."
                };
            }
            return new PositionOperationResult
            {
                Result = PositionOperationStatus.None
            };

        }

    }
}
