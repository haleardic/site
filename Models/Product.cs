using System.ComponentModel.DataAnnotations;

namespace TrendSayfam.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public string? ImageUrl { get; set; }

        public string? Size { get; set; }

        public string Gender { get; set; } = "Unisex";

        public List<ProductCategory> ProductCategories { get; set; } = new();

        public List<ProductImage> ProductImages { get; set; } = new(); // Çoklu görsel ilişkisi
    }
}
