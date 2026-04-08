using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace CrownAndBrim.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? GoogleId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
        
        [Required]
        public string Role { get; set; } = "Customer"; 
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsVendor { get; set; } = false;
        public bool IsAdmin { get; set; } = false;

        // Navigation properties
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual VendorProfile? VendorProfile { get; set; }
        public virtual ICollection<CustomHatRequest> CustomRequests { get; set; } = new List<CustomHatRequest>();
    }
}
