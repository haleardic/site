namespace TrendSayfam.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        // Seçilen beden ya da numara bilgisi
        public string? SelectedSize { get; set; }

        // Ürünü detayları için (view'de kullanılır)
        public Product? Product { get; set; }
    }
}
