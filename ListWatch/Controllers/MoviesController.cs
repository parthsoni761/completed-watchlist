using ListWatch.Data; // <-- Add this using statement
using ListWatch.DTOs; // <-- Add this using statement
using ListWatch.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // <-- Add this using statement
using System.Security.Claims; // <-- Add this using statement

namespace ListWatch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class MoviesController : ControllerBase
    {
        private readonly ITmdbService _tmdbService;
        private readonly AppDbContext _db; // <-- Inject the AppDbContext
        private readonly ILogger<MoviesController> _logger;

        public MoviesController(ITmdbService tmdbService, AppDbContext db, ILogger<MoviesController> logger)
        {
            _tmdbService = tmdbService;
            _db = db;
            _logger = logger;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                throw new UnauthorizedAccessException("User ID claim not found in token.");
            return userId;
        }

        [HttpGet("discover")]
        [AllowAnonymous] // This allows the landing page to access it without a token
        public async Task<ActionResult<IEnumerable<MovieDto>>> Discover(
            [FromQuery] string type, // "movie" or "tv"
            [FromQuery] string? list, // "popular" or "top_rated"
            [FromQuery] string? genre)
        {
            try
            {
                var results = await _tmdbService.DiscoverAsync(type, list, genre);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during discovery.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }
        // --- THIS IS THE REWRITTEN Search METHOD ---
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<MovieSearchResultDto>>> Search([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest("Search query cannot be empty.");

            try
            {
                var userId = GetCurrentUserId();

                // Step 1: Get the generic search results from TMDb.
                var searchResults = await _tmdbService.SearchAsync(query);

                // Step 2: Get a simple lookup of the user's entire watchlist from our database.
                // Using a HashSet provides extremely fast O(1) lookups.
                var userWatchlistLookup = await _db.WatchListItems
                    .Where(w => w.UserId == userId)
                    .Select(w => new { TmdId = w.Movie.TmdId, w.IsFavorite })
                    .ToDictionaryAsync(w => w.TmdId, w => w.IsFavorite);

                // Step 3: "Stitch" the two datasets together.
                var response = searchResults.Select(movie => new MovieSearchResultDto
                {
                    // Copy all base properties from the search result
                    Id = movie.Id,
                    Title = movie.Title,
                    Type = movie.Type,
                    Genres = movie.Genres,
                    Rating = movie.Rating,
                    ReleaseYear = movie.ReleaseYear,
                    Description = movie.Description,
                    TotalEpisodes = movie.TotalEpisodes,
                    PosterUrl = movie.PosterUrl,
                    TrailerUrl = movie.TrailerUrl,

                    // Add our user-specific flags
                    IsOnWatchlist = userWatchlistLookup.ContainsKey(movie.Id),
                    IsFavorite = userWatchlistLookup.TryGetValue(movie.Id, out var isFav) && isFav
                }).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while searching for '{Query}'.", query);
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        // (The GetPopular endpoint remains unchanged)
        [HttpGet("popular")]
        public async Task<IActionResult> GetPopular()
        {
            try
            {
                var results = await _tmdbService.GetPopularAsync();
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching popular items.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }
    }
}