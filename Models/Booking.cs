using System.ComponentModel.DataAnnotations;

namespace Koi.Tourism.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        [Required]
        public int TourSlotId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Range(1, 100)]
        public int Quantity { get; set; }

        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navs
        public ApplicationUser? User { get; set; }
        public TourSlot? TourSlot { get; set; }
        public Payment? Payment { get; set; }
        public Feedback? Feedback { get; set; }
    }
}
