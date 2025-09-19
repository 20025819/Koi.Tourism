using System.ComponentModel.DataAnnotations;

namespace Koi.Tourism.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required, StringLength(60)]
        public string Name { get; set; } = string.Empty;

        public ICollection<TourPackage> Packages { get; set; } = new List<TourPackage>();
    }
}
