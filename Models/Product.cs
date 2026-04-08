using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrownAndBrim.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required]
        public int CategoryId { get; set; }

        public int? VendorId { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        public decimal Price { get; set; }
        
        public int StockQuantity { get; set; }
        
        [Required]
        public string ImageUrl { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string Material { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string BrimStyle { get; set; } = string.Empty;

        // Navigation properties
        public virtual Category? Category { get; set; }
        
        [ForeignKey("VendorId")]
        public virtual VendorProfile? Vendor { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
