using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace TrendSayfam.ViewModels
{
    public class ProductCreateViewModel
    {
        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int Stock { get; set; }

        public string? Size { get; set; }

        public string Gender { get; set; } = "Unisex";

        [Required]
        public string ImageUrl { get; set; } = null!;
    }
}
