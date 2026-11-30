using TheOffice.Application.Interfaces.Repositories;
using TheOffice.Application.Interfaces.Services;
using TheOffice.Domain.Entities;

namespace TheOffice.Application.Services
{
    public class TimeReportService(
        ITimeReportRepository timeReportRepository)
        : ITimeReportService
    {
        public Task<TimeReport> AddAsync(TimeReport timeReport)
        {
            return timeReportRepository.AddAsync(timeReport);
        }

        public Task DeleteAsync(int id)
        {
            return timeReportRepository.DeleteAsync(id);
        }

        public Task<IEnumerable<TimeReport>> GetAllAsync()
        {
            return timeReportRepository.GetAllAsync();
        }

        public async Task<IEnumerable<TimeReport>> GetByEmployeeAndPeriodAsync(
            int employeeId,
            DateOnly fromDate,
            DateOnly toDate)
        {
            return await timeReportRepository.GetByEmployeeAndPeriodAsync(
                employeeId,
                fromDate,
                toDate);
        }

        public Task<TimeReport?> GetByIdAsync(int id)
        {
            return timeReportRepository.GetByIdAsync(id);
        }

        public Task UpdateAsync(TimeReport timeReport)
        {
            return timeReportRepository.UpdateAsync(timeReport);
        }
    }
}