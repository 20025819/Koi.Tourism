using System.ComponentModel.DataAnnotations;

namespace Koi.Tourism.Models
{
    public class TourSlot
    {
        public int TourSlotId { get; set; }

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public int Capacity { get; set; }

        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        public int TourPackageId { get; set; }
        public TourPackage TourPackage { get; set; } = default!;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
