using SmartShift.Models;
using SmartShift.Services.AvailabilityDto;



namespace SmartShift.Services.AvailabilityServiceInterface
{
    public interface IAvailabilityInterface
    {
        public Task<List<Availability>> GetAllAvailabilities();
        public Task<Availability> GetAvailabilityById(int id);
        public Task CreateAvailability(AvailabilitysDto availability);
        public Task<bool> UpdateAvailability(int id, AvailabilitysDto availability);
        public Task<bool> DeleteAvailability(int id);
    }
}
