using System.ComponentModel.DataAnnotations;

namespace Koi.Tourism.Models
{
    public class TourPackage
    {
        public int TourPackageId { get; set; }

        [Required, StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        public int DurationDays { get; set; }
        public int GroupSizeLimit { get; set; }

        [DataType(DataType.Currency)]
        public decimal BasePrice { get; set; }

        // FKs
        public int AgencyId { get; set; }
        public Agency Agency { get; set; } = default!;

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        // Navs
        public ICollection<PackageImage> Images { get; set; } = new List<PackageImage>();
        public ICollection<TourSlot> Slots { get; set; } = new List<TourSlot>();
        public ICollection<TourPackageGuide> GuideLinks { get; set; } = new List<TourPackageGuide>();
    }

    public class PackageImage
    {
        public int PackageImageId { get; set; }
        [Required] public string Url { get; set; } = string.Empty;

        public int TourPackageId { get; set; }
        public TourPackage TourPackage { get; set; } = default!;
    }

    public class TourPackageGuide
    {
        public int TourPackageId { get; set; }
        public TourPackage TourPackage { get; set; } = default!;

        public int TourGuideId { get; set; }
        public TourGuide TourGuide { get; set; } = default!;
    }
}
