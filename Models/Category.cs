using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace TrendSayfam.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public List<ProductCategory> ProductCategories { get; set; } = new();
    }
}
