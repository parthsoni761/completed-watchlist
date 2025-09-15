namespace ListWatch.DTOs
{
    public class WatchListItemDto
    {
        // User-specific data from the WatchListItems table
        public int Id { get; set; }
        public string Status { get; set; } = "To Watch";
        public bool IsFavorite { get; set; }
        public int? UserRating { get; set; }
        public int? CompletedEpisodes { get; set; }

        // General movie data from the linked Movie table
        public int MovieId { get; set; }
        public int TmdId { get; set; }
        public string ItemType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PosterUrl { get; set; } = string.Empty;
        public string TrailerUrl { get; set; } = string.Empty;
        public int? ReleaseYear { get; set; }
        public double Rating { get; set; }
        public int? TotalEpisodes { get; set; }
        public string Genres { get; set; } = string.Empty;

    }

    public class UpdateWatchListItemDto
    {
        public string? Status { get; set; }
        public bool? IsFavorite { get; set; }
        public int? UserRating { get; set; }
        public int? CompletedEpisodes { get; set; }
    }
}