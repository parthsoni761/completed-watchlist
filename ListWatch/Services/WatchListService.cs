using AutoMapper;
using ListWatch.Data;
using ListWatch.DTOs;
using ListWatch.Models;
using ListWatch.Results;
using Microsoft.EntityFrameworkCore;

namespace ListWatch.Services
{
    public class WatchListService : IWatchListService
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;
        private readonly ITmdbService _tmdbService;
        private readonly ILogger<WatchListService> _logger;

        public WatchListService(AppDbContext db, IMapper mapper, ITmdbService tmdbService, ILogger<WatchListService> logger)
        {
            _db = db;
            _mapper = mapper;
            _tmdbService = tmdbService;
            _logger = logger;
        }

        public async Task<ServiceResult<WatchListItemDto>> CreateAsync(CreateWatchListItemDto dto, int userId)
        {
            // Step 1: Check if the movie already exists in our central "Movies" table.
            var movie = await _db.Movies.FirstOrDefaultAsync(m => m.TmdId == dto.TmdId && m.ItemType == dto.ItemType);

            // Step 2: If not, fetch it from TMDb and save it to our database.
            if (movie == null)
            {
                var movieDetailsDto = await _tmdbService.GetByIdAsync(dto.TmdId, dto.ItemType);
                if (movieDetailsDto == null)
                {
                    _logger.LogWarning("Could not find movie with TMDb ID {TmdId}", dto.TmdId);
                    return ServiceResult<WatchListItemDto>.NotFound("Movie not found in the external database.");
                }
                movie = _mapper.Map<Movie>(movieDetailsDto);
                _db.Movies.Add(movie);
                await _db.SaveChangesAsync();
            }

            // Step 3: Check if the user already has this specific movie on their list.
            if (await _db.WatchListItems.AnyAsync(w => w.MovieId == movie.Id && w.UserId == userId))
                return ServiceResult<WatchListItemDto>.Conflict("Item is already in the watchlist.");

            // Step 4: Create and save the new watchlist item.
            var newWatchlistItem = new WatchListItems { UserId = userId, MovieId = movie.Id };
            _db.WatchListItems.Add(newWatchlistItem);
            await _db.SaveChangesAsync();

            newWatchlistItem.Movie = movie;
            return ServiceResult<WatchListItemDto>.Success(_mapper.Map<WatchListItemDto>(newWatchlistItem));
        }

        public async Task<PaginatedResult<WatchListItemDto>> GetAllByUserIdAsync(
    int userId, string? status, string? type, string? genre, int pageNumber, int pageSize)
        {
            var query = _db.WatchListItems
                .Include(w => w.Movie)
                .Where(w => w.UserId == userId)
                .AsQueryable();

            // --- Apply Filters ---
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(i => i.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(type))
            {
                query = query.Where(i => i.Movie.ItemType == type);
            }

            // For genres, which are comma-separated, we use a 'Contains' search.
            if (!string.IsNullOrWhiteSpace(genre))
            {
                query = query.Where(i => i.Movie.Genres.Contains(genre));
            }

            // Get the total count of items that match the filters *before* pagination.
            var totalCount = await query.CountAsync();

            // Apply Sorting (default sort for now, can be expanded later)
            query = query.OrderByDescending(i => i.Id);

            // Apply Pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var mappedItems = _mapper.Map<List<WatchListItemDto>>(items);

            return new PaginatedResult<WatchListItemDto>(mappedItems, totalCount, pageNumber, pageSize);
        }

        public async Task<WatchListItemDto?> GetByIdAsync(int watchListItemId)
        {
            var item = await _db.WatchListItems
                .Include(w => w.Movie)
                .FirstOrDefaultAsync(w => w.Id == watchListItemId);
            return _mapper.Map<WatchListItemDto>(item);
        }

        public async Task<ServiceResult> UpdateAsync(int watchListItemId, UpdateWatchListItemDto dto, int userId)
        {
            var item = await _db.WatchListItems.FirstOrDefaultAsync(w => w.Id == watchListItemId);

            if (item == null) return ServiceResult.NotFound("Watchlist item not found.");
            if (item.UserId != userId) return ServiceResult.Failure("You are not authorized to update this item.");

            // Map the updatable fields
            if (dto.Status != null) item.Status = dto.Status;
            if (dto.IsFavorite.HasValue) item.IsFavorite = dto.IsFavorite.Value;
            if (dto.UserRating.HasValue) item.UserRating = dto.UserRating.Value;
            if (dto.CompletedEpisodes.HasValue) item.CompletedEpisodes = dto.CompletedEpisodes.Value;

            await _db.SaveChangesAsync();
            return ServiceResult.Success();
        }
        public async Task<ServiceResult> ToggleFavoriteAsync(int watchListItemId, int userId)
        {
            // Step 1: Find the specific watchlist item.
            var item = await _db.WatchListItems.FirstOrDefaultAsync(w => w.Id == watchListItemId);

            // Step 2: Perform checks.
            if (item == null)
                return ServiceResult.NotFound("Watchlist item not found.");

            if (item.UserId != userId)
                return ServiceResult.Failure("You are not authorized to modify this item.", ServiceResultType.Error);

            // Step 3: Perform the action - flip the boolean value.
            item.IsFavorite = !item.IsFavorite;

            // Step 4: Save the change to the database.
            await _db.SaveChangesAsync();

            return ServiceResult.Success();
        }
        public async Task<ServiceResult> DeleteAsync(int watchListItemId, int userId)
        {
            var item = await _db.WatchListItems.FirstOrDefaultAsync(i => i.Id == watchListItemId);
            if (item == null) return ServiceResult.NotFound();
            if (item.UserId != userId) return ServiceResult.Failure("You are not authorized to delete this item.");

            _db.WatchListItems.Remove(item);
            await _db.SaveChangesAsync();
            return ServiceResult.Success();
        }
    }
}