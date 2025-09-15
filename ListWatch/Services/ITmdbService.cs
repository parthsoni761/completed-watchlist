using ListWatch.DTOs;
namespace ListWatch.Services
{ 
    public interface ITmdbService { 
        Task<IEnumerable<MovieDto>> SearchAsync(string query); 
        Task<IEnumerable<MovieDto>> GetPopularAsync(); 
        Task<MovieDto?> GetByIdAsync(int id, string type);
        Task<IEnumerable<MovieDto>> DiscoverAsync(string type, string? list, string? genre);

    }
}