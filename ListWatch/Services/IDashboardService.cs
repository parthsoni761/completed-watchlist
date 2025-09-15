using ListWatch.DTOs;

namespace ListWatch.Services
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetSummaryAsync(int userId);
    }
}
