using Microsoft.EntityFrameworkCore;
using SmartShift.Data;
using SmartShift.Models;
using SmartShift.Services.AvailabilityDto;
using SmartShift.Services.AvailabilityServiceInterface;
using SmartShift.Services.HelperMethodsResult;

namespace SmartShift.Services
{
    public class AvailabilityService : IAvailabilityInterface
    {

        private readonly AppDbContext _db;

        public AvailabilityService(AppDbContext db)
        {
            _db = db;
        }
        public async Task<AvailabilityOperationResult> CreateAvailability(AvailabilitysDto availability)
        {
            var isEmployeeValid = await IsEmployeeValid(availability.EmployeeId);
            if (!isEmployeeValid)
            {
                return new AvailabilityOperationResult
                {
                    Message = "Employee does not exist or is not active.",
                    Status = AvailabilityOperationStatus.NotFound,
                };
            }

            var isAvailabilityUnique = await IsAvailabilityUnique(availability.EmployeeId, availability.Date, null);
            if (!isAvailabilityUnique)
            {
                return new AvailabilityOperationResult
                {
                    Message = "Availability for this employee on the specified date already exists.",
                    Status = AvailabilityOperationStatus.Conflict,
                };
            }


            var newAvailability = new Availability
            {
                EmployeeId = availability.EmployeeId,
                Date = availability.Date,
                IsAvailable = availability.IsAvailable
            };
            _db.Availabilities.Add(newAvailability);
            await _db.SaveChangesAsync();
            return new AvailabilityOperationResult
            {
                Message = "Availability created successfully.",
                Status = AvailabilityOperationStatus.None,
            };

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

        public async Task<AvailabilityOperationResult> UpdateAvailability(int id, AvailabilitysDto availability)
        {


            var availabilityToUpdate = await _db.Availabilities.FirstOrDefaultAsync(a => a.Id == id);
            if (availabilityToUpdate != null)
            {
                availabilityToUpdate.EmployeeId = availability.EmployeeId;
                availabilityToUpdate.Date = availability.Date;
                availabilityToUpdate.IsAvailable = availability.IsAvailable;

                await _db.SaveChangesAsync();
                return new AvailabilityOperationResult {Status = AvailabilityOperationStatus.None};
            }
            var isEmployeeValid = await IsEmployeeValid(availability.EmployeeId);
            if (!isEmployeeValid)
            {
                return new AvailabilityOperationResult
                {
                    Message = "Employee does not exist or is not active.",
                    Status = AvailabilityOperationStatus.NotFound,
                };
            }

            var isAvailabilityUnique = await IsAvailabilityUnique(availability.EmployeeId, availability.Date, id);
            if (!isAvailabilityUnique)
            {
                return new AvailabilityOperationResult
                {
                    Message = "Availability for this employee on the specified date already exists.",
                    Status = AvailabilityOperationStatus.Conflict,
                };
            }

            return new AvailabilityOperationResult { Message = "No availability found", Status = AvailabilityOperationStatus.NotFound};
        }

        //helper methods

        private async Task<bool> IsEmployeeValid(int id)
        {

            return await _db.Employees.AnyAsync(e => e.Id == id && e.IsActive == true);

        }


        private async Task<bool> IsAvailabilityUnique(int employeeId, DateOnly date, int? excludeAvailabilityId)
        {
            return !await _db.Availabilities.AnyAsync(a => a.EmployeeId == employeeId && a.Date == date && excludeAvailabilityId != a.Id);
        }
    }
}
