using ListWatch.DTOs;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ListWatch.Services
{
    /// <summary>
    /// Service implementation for fetching data from The Movie Database (TMDb) API.
    /// </summary>
    public class TmdbService : ITmdbService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly ILogger<TmdbService> _logger;
        private const string ImageBaseUrl = "https://image.tmdb.org/t/p/w500";
        private const string YouTubeBaseUrl = "https://www.youtube.com/watch?v=";
        private readonly Dictionary<string, int> _genreIdMap = new(StringComparer.OrdinalIgnoreCase)
        {
            { "action", 28 },
            { "comedy", 35 },
            { "horror", 27 },
            { "romance", 10749 },
            { "thriller", 53 },
            { "drama", 18 },
            { "sci-fi", 878 }
        };
        public TmdbService(IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<TmdbService> logger)
        {
            _httpClient = httpClientFactory.CreateClient("TMDb");
            _apiKey = configuration["TMDb:ApiKey"] ?? throw new InvalidOperationException("TMDb API key is not configured in appsettings.json.");
            _httpClient.BaseAddress = new Uri("https://api.themoviedb.org/3/");
            _logger = logger;
        }

        public async Task<IEnumerable<MovieDto>> SearchAsync(string query)
        {
            // Step 1: Perform the initial lightweight searches
            var movieSearchTask = GetTmdbDataAsync<TmdbSearchResult>($"search/movie?api_key={_apiKey}&query={Uri.EscapeDataString(query)}");
            var tvSearchTask = GetTmdbDataAsync<TmdbSearchResult>($"search/tv?api_key={_apiKey}&query={Uri.EscapeDataString(query)}");
            await Task.WhenAll(movieSearchTask, tvSearchTask);

            // Step 2: Take the top 5 results from each category
            var topMovies = movieSearchTask.Result?.Results.Take(5) ?? Enumerable.Empty<TmdbResultItem>();
            var topTvShows = tvSearchTask.Result?.Results.Take(5) ?? Enumerable.Empty<TmdbResultItem>();

            // Step 3: Create a list of tasks to fetch the full details for each of the top items.
            // We reuse our GetByIdAsync method to do the heavy lifting!
            var detailTasks = new List<Task<MovieDto?>>();

            foreach (var movie in topMovies)
            {
                detailTasks.Add(GetByIdAsync(movie.Id, "movie"));
            }
            foreach (var tvShow in topTvShows)
            {
                detailTasks.Add(GetByIdAsync(tvShow.Id, "tv"));
            }

            // Step 4: Run all the detail-fetching tasks in parallel for maximum performance.
            var detailedResults = await Task.WhenAll(detailTasks);

            // Step 5: Filter out any potential nulls (if an API call failed) and return the list.
            return detailedResults.Where(dto => dto != null).ToList()!;
        }

        // This method for "Popular" can remain lightweight as a design choice.
        public async Task<IEnumerable<MovieDto>> GetPopularAsync()
        {
            var movieTask = GetTmdbDataAsync<TmdbSearchResult>($"movie/popular?api_key={_apiKey}");
            var tvTask = GetTmdbDataAsync<TmdbSearchResult>($"tv/popular?api_key={_apiKey}");
            await Task.WhenAll(movieTask, tvTask);
            var movies = movieTask.Result?.Results.Select(r => ToMovieDto(r, "movie")) ?? Enumerable.Empty<MovieDto>();
            var tvShows = tvTask.Result?.Results.Select(r => ToMovieDto(r, "tv")) ?? Enumerable.Empty<MovieDto>();
            return movies.Concat(tvShows);
        }

        public async Task<IEnumerable<MovieDto>> DiscoverAsync(string type, string? list, string? genre)
        {
            string endpoint;

            if (!string.IsNullOrEmpty(genre) && _genreIdMap.TryGetValue(genre, out var genreId))
            {
                endpoint = $"discover/{type}?api_key={_apiKey}&with_genres={genreId}&sort_by=popularity.desc";
            }
            else if (!string.IsNullOrEmpty(list) && ("popular".Equals(list, StringComparison.OrdinalIgnoreCase) || "top_rated".Equals(list, StringComparison.OrdinalIgnoreCase)))
            {
                endpoint = $"{type}/{list.ToLowerInvariant()}?api_key={_apiKey}";
            }
            else
            {
                endpoint = $"{type}/popular?api_key={_apiKey}";
            }

            var result = await GetTmdbDataAsync<TmdbSearchResult>(endpoint);
            var items = result?.Results ?? Enumerable.Empty<TmdbResultItem>();

            return items.Select(r =>
            {
                var dto = ToMovieDto(r, type);
                if (!string.IsNullOrEmpty(genre))
                {
                    dto.Genres = new List<string> { ToTitleCase(genre) };
                }
                return dto;
            });
        }
        private static string ToTitleCase(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return char.ToUpper(text[0]) + text.Substring(1).ToLower();
        }

        // THIS METHOD IS STILL REQUIRED as it is now used by SearchAsync
        public async Task<MovieDto?> GetByIdAsync(int id, string type)
        {
            if (type != "movie" && type != "tv") return null;

            var detailsTask = GetTmdbDataAsync<TmdbItemDetails>($"{type}/{id}?api_key={_apiKey}");
            var videosTask = GetTmdbDataAsync<TmdbVideosResult>($"{type}/{id}/videos?api_key={_apiKey}");
            await Task.WhenAll(detailsTask, videosTask);

            var details = detailsTask.Result;
            if (details == null) return null;

            var trailerKey = videosTask.Result?.Results
                .FirstOrDefault(v => "YouTube".Equals(v.Site, StringComparison.OrdinalIgnoreCase) && "Trailer".Equals(v.Type, StringComparison.OrdinalIgnoreCase))?.Key;

            return ToMovieDto(details, type, trailerKey);
        }

        private async Task<T?> GetTmdbDataAsync<T>(string endpoint)
        {
            try { return await _httpClient.GetFromJsonAsync<T>(endpoint); }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception during TMDb API call to {Endpoint}", endpoint);
                return default;
            }
        }

        // --- DTO Mapping Helpers ---

        // Mapper for a basic item (from search/popular results)
        private static MovieDto ToMovieDto(TmdbResultItem item, string type) => new()
        {
            Id = item.Id,
            Title = type == "movie" ? item.Title : item.Name,
            Type = type,
            Rating = item.VoteAverage,
            ReleaseYear = (type == "movie" ? item.ReleaseDate : item.FirstAirDate)?.Year,
            Description = item.Overview,
            PosterUrl = !string.IsNullOrEmpty(item.PosterPath) ? $"{ImageBaseUrl}{item.PosterPath}" : string.Empty,
        };

        // Overloaded mapper for a detailed item (from GetByIdAsync)
        private static MovieDto ToMovieDto(TmdbItemDetails item, string type, string? trailerKey) => new()
        {
            Id = item.Id,
            Title = type == "movie" ? item.Title : item.Name,
            Type = type,
            Genres = item.Genres.Select(g => g.Name).ToList(),
            Rating = item.VoteAverage,
            ReleaseYear = (type == "movie" ? item.ReleaseDate : item.FirstAirDate)?.Year,
            Description = item.Overview,
            TotalEpisodes = type == "tv" ? item.NumberOfEpisodes : null,
            PosterUrl = !string.IsNullOrEmpty(item.PosterPath) ? $"{ImageBaseUrl}{item.PosterPath}" : string.Empty,
            TrailerUrl = !string.IsNullOrEmpty(trailerKey) ? $"{YouTubeBaseUrl}{trailerKey}" : string.Empty
        };



        private class TmdbSearchResult { [JsonPropertyName("results")] public List<TmdbResultItem> Results { get; set; } = new(); }

        private class TmdbResultItem
        {
            [JsonPropertyName("id")] public int Id { get; set; }
            [JsonPropertyName("title")] public string Title { get; set; } = string.Empty;
            [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
            [JsonPropertyName("poster_path")] public string PosterPath { get; set; } = string.Empty;
            [JsonPropertyName("overview")] public string Overview { get; set; } = string.Empty;
            [JsonPropertyName("vote_average")] public double VoteAverage { get; set; }
            [JsonPropertyName("release_date")] public DateTime? ReleaseDate { get; set; }
            [JsonPropertyName("first_air_date")] public DateTime? FirstAirDate { get; set; }
        }

        private class TmdbItemDetails : TmdbResultItem
        {
            [JsonPropertyName("genres")] public List<TmdbGenre> Genres { get; set; } = new();
            [JsonPropertyName("number_of_episodes")] public int? NumberOfEpisodes { get; set; }
        }

        private class TmdbGenre { [JsonPropertyName("name")] public string Name { get; set; } = string.Empty; }
        private class TmdbVideosResult { [JsonPropertyName("results")] public List<TmdbVideo> Results { get; set; } = new(); }
        private class TmdbVideo
        {
            [JsonPropertyName("key")] public string Key { get; set; } = string.Empty;
            [JsonPropertyName("type")] public string Type { get; set; } = string.Empty;
            [JsonPropertyName("site")] public string Site { get; set; } = string.Empty;
        }
    }
}