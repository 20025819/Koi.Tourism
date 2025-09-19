using System.ComponentModel.DataAnnotations;

namespace Koi.Tourism.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Range(0, 1000000)]
        public decimal Amount { get; set; }

        public PaymentStatus Status { get; set; } = PaymentStatus.Unpaid;

        public DateTime? PaidAt { get; set; }

        [StringLength(120)]
        public string? Reference { get; set; }

        public Booking? Booking { get; set; }
    }
}
