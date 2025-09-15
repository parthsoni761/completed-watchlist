using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ListWatch.Models
{
    public class Movie
    {
        public int Id { get; set; } // Our local Primary Key
        public int TmdId { get; set; }
        public string ItemType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PosterUrl { get; set; } = string.Empty;
        public string TrailerUrl { get; set; } = string.Empty;
        public int? ReleaseYear { get; set; }
        public double Rating { get; set; }
        public int? TotalEpisodes { get; set; }

        // --- NEW PROPERTY ---
        public string Genres { get; set; } = string.Empty; // Store genres as a comma-separated string

        public ICollection<WatchListItems> WatchListItems { get; set; } = new List<WatchListItems>();
    }
}
