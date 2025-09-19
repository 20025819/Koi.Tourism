using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Koi.Tourism.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required, StringLength(80)]
        public string FullName { get; set; } = string.Empty;

        // Convenience: friendly name for navbar etc.
        public string DisplayName =>
            string.IsNullOrWhiteSpace(FullName)
                ? (UserName?.Split('@').FirstOrDefault() ?? UserName ?? "User")
                : FullName;
    }
}
