using System.ComponentModel.DataAnnotations;

namespace Koi.Tourism.Models
{
    public class TourGuide
    {
        public int TourGuideId { get; set; }

        [Required, StringLength(80)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Bio { get; set; }

        public int? AgencyId { get; set; }
        public Agency? Agency { get; set; }

        public ICollection<TourPackageGuide> PackageLinks { get; set; } = new List<TourPackageGuide>();
    }
}
