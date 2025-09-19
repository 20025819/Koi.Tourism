using System.ComponentModel.DataAnnotations;

namespace Koi.Tourism.Models
{
    public class Feedback
    {
        public int FeedbackId { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(1000)]
        public string? Comments { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool Visible { get; set; } = true;

        public Booking? Booking { get; set; }
    }
}
