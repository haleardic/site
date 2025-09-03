using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TrendSayfam.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "Adres zorunludur.")]
        public string Address { get; set; } = null!;

        // İlişkisel veriler
        public List<Order>? Orders { get; set; }
        public List<Favorite>? Favorites { get; set; }

        // Opsiyonel alanlar
        public string? City { get; set; }
        public string? District { get; set; }
    }
}
