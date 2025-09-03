using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TrendSayfam.Models; 

namespace TrendSayfam.Models
{
    public class ProductImage
    {
        public int Id { get; set; }

        [Required]
        public string ImagePath { get; set; } = null!;

        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;
    }
}
