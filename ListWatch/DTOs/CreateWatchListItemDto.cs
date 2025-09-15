using System.ComponentModel.DataAnnotations;

namespace ListWatch.DTOs
{
    public class CreateWatchListItemDto
    {
        [Required]
        public int TmdId { get; set; }

        [Required]
        public string ItemType { get; set; } = string.Empty;
    }
}