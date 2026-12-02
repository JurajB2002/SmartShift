using SmartShift.Models;
using SmartShift.Services.AvailabilityDto;
using SmartShift.Services.HelperMethodsResult;



namespace SmartShift.Services.AvailabilityServiceInterface
{
    public interface IAvailabilityInterface
    {
        public Task<List<Availability>> GetAllAvailabilities();
        public Task<Availability> GetAvailabilityById(int id);
        public Task<AvailabilityOperationResult> CreateAvailability(AvailabilitysDto availability);
        public Task<AvailabilityOperationResult> UpdateAvailability(int id, AvailabilitysDto availability);
        public Task<bool> DeleteAvailability(int id);
    }
}
