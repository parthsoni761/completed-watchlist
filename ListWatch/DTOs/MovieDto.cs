namespace ListWatch.DTOs
{
    public class MovieDto
    {
        public int Id { get; set; } // This is the ID from TMDb
        public string Title { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // "movie" or "tv"
        public List<string> Genres { get; set; } = new();
        public double Rating { get; set; }
        public int? ReleaseYear { get; set; }
        public string Description { get; set; } = string.Empty;
        public int? TotalEpisodes { get; set; }
        public string PosterUrl { get; set; } = string.Empty;
        public string TrailerUrl { get; set; } = string.Empty;
    }
}