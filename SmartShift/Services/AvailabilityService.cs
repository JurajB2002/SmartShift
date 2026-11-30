using Microsoft.EntityFrameworkCore;
using SmartShift.Data;
using SmartShift.Models;
using SmartShift.Services.AvailabilityDto;
using SmartShift.Services.AvailabilityServiceInterface;

namespace SmartShift.Services
{
    public class AvailabilityService : IAvailabilityInterface
    {

        private readonly AppDbContext _db;

        public AvailabilityService(AppDbContext db)
        {
            _db = db;
        }
        public async Task CreateAvailability(AvailabilitysDto availability)
        {
            var newAvailability = new Availability
            {
                EmployeeId = availability.EmployeeId,
                Date = availability.Date,
                IsAvailable = availability.IsAvailable
            };
            _db.Availabilities.Add(newAvailability);
            await _db.SaveChangesAsync();

        }

        public async Task<bool> DeleteAvailability(int id)
        {
            var availability = await _db.Availabilities.FindAsync(id);
            if (availability != null)
            {
                _db.Availabilities.Remove(availability);
                await _db.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<List<Availability>> GetAllAvailabilities()
        {
            return await _db.Availabilities.ToListAsync();
        }

        public async Task<Availability> GetAvailabilityById(int id)
        {
            return await _db.Availabilities.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<bool> UpdateAvailability(int id, AvailabilitysDto availability)
        {
            var availabilityToUpdate = await _db.Availabilities.FirstOrDefaultAsync(a => a.Id == id);
            if (availabilityToUpdate != null)
            {
                availabilityToUpdate.EmployeeId = availability.EmployeeId;
                availabilityToUpdate.Date = availability.Date;
                availabilityToUpdate.IsAvailable = availability.IsAvailable;

                await _db.SaveChangesAsync();
                return true;
            }
            return false;
        }

        //helper methods

        private async Task<bool> IsEmployeeValid(int id)
        {

        }
    }
}
