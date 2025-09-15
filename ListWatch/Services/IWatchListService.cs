using ListWatch.DTOs;
using ListWatch.Results;
namespace ListWatch.Services
{
    public interface IWatchListService
    {
        Task<PaginatedResult<WatchListItemDto>> GetAllByUserIdAsync(
            int userId,
            string? status,
            string? type,
            string? genre,
            int pageNumber,
            int pageSize); 
        Task<WatchListItemDto?> GetByIdAsync(int watchListItemId);

        Task<ServiceResult<WatchListItemDto>> CreateAsync(CreateWatchListItemDto dto, int userId);
        Task<ServiceResult> UpdateAsync(int watchListItemId, UpdateWatchListItemDto dto, int userId);
        Task<ServiceResult> DeleteAsync(int watchListItemId, int userId);
        Task<ServiceResult> ToggleFavoriteAsync(int watchListItemId, int userId);
    }
}