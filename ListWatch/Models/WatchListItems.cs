namespace ListWatch.Models
{
    public class WatchListItems
    {
        public int Id { get; set; }

        // --- COLUMNS REMOVED ---
        // public string Title { get; set; }
        // public string ItemType { get; set; }
        // public string Genre { get; set; }
        // public int ReleaseYear { get; set; }
        // public int? Rating { get; set; } // Replaced with UserRating

        // --- NEW COLUMNS ---
        public int MovieId { get; set; } // Foreign Key to the Movie table
        public Movie Movie { get; set; } = null!;

        public int? UserRating { get; set; } // User's personal rating (1-5)

        // --- EXISTING USER-SPECIFIC COLUMNS ---
        public string Status { get; set; } = "To Watch";
        public bool IsFavorite { get; set; }
        public int? CompletedEpisodes { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}