using System.ComponentModel.DataAnnotations;

namespace TrendSayfam.Models
{
    public class OrderViewModel
    {
        [Required]
        public string? FullName { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "Telefon numarası 11 haneli olmalı.")]
        [RegularExpression(@"^05\d{9}$", ErrorMessage = "Telefon 05 ile başlamalı ve 11 haneli olmalı.")]
        public string? Phone { get; set; }

        // ✅ Dropdown için kayıtlı adres listesi
        public List<string>? AddressList { get; set; }

        // ✅ Seçilen adres (dropdown)
        public string? SelectedAddress { get; set; }

        // ✅ Yeni girilen adres (opsiyonel)
        public string? NewAddress { get; set; }

        [Required]
        [RegularExpression(@"^\d{16}$", ErrorMessage = "Kart numarası 16 haneli rakam olmalı.")]
        public string? CardNumber { get; set; }

        [Required]
        public string? CardHolder { get; set; }

        [Required]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{2}$", ErrorMessage = "Tarih MM/YY formatında olmalı.")]
        public string? ExpiryDate { get; set; }

        [Required]
        [StringLength(4, MinimumLength = 3, ErrorMessage = "CVC 3 veya 4 haneli olmalı.")]
        public string? CVC { get; set; }
    }
}
