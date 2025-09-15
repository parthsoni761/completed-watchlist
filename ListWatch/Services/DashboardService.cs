using AutoMapper;
using ListWatch.Data;
using ListWatch.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ListWatch.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;

        public DashboardService(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<DashboardDto> GetSummaryAsync(int userId)
        {
            var userItems = await _db.WatchListItems
                .Include(w => w.Movie)
                .Where(w => w.UserId == userId)
                .ToListAsync();

            if (!userItems.Any()) return new DashboardDto(); // Return empty if no items

            var totalItems = userItems.Count;
            var completedItems = userItems.Count(i => "Completed".Equals(i.Status, StringComparison.OrdinalIgnoreCase));

            var topRatedItems = _db.WatchListItems
                .OrderByDescending(i => i.UserRating)
                .Take(5)
                .ToList();

            return new DashboardDto
            {
                TotalItems = totalItems,
                CompletedItems = completedItems,
                PendingItems = totalItems - completedItems,
                FavoriteItems = userItems.Count(i => i.IsFavorite),
                TopRatedItems = _mapper.Map<List<WatchListItemDto>>(topRatedItems)
            };
        }
    }
}