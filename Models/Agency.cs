using System.ComponentModel.DataAnnotations;

namespace Koi.Tourism.Models
{
    public class Agency
    {
        public int AgencyId { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [StringLength(800)]
        public string? Description { get; set; }

        [Url]
        public string? LogoUrl { get; set; }

        [Required]
        public string OwnerUserId { get; set; } = string.Empty;

        // Optional extended fields to satisfy brief
        [StringLength(200)]
        public string? Services { get; set; }

        [StringLength(400)]
        public string? GuideBio { get; set; }

        public string? Phone { get; set; }

        // Navigation
        public ApplicationUser? Owner { get; set; }
        public ICollection<TourGuide> Guides { get; set; } = new List<TourGuide>();
        public ICollection<TourPackage> Packages { get; set; } = new List<TourPackage>();
    }
}
