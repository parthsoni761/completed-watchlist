namespace ListWatch.DTOs
{
    /// 
    /// Represents a search result item, extending the base MovieDto
    /// with flags specific to the current user's watchlist.
    /// 
    public class MovieSearchResultDto : MovieDto
    {
        public bool IsOnWatchlist { get; set; }
        public bool IsFavorite { get; set; }
    }
}