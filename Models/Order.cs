using System;
using System.Collections.Generic;

namespace TrendSayfam.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }

        public string? CardNumber { get; set; }
        public string? CardHolder { get; set; }
        public string? ExpiryDate { get; set; }
        public string? CVC { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
        public DateTime OrderDate => CreatedAt;
       
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string OrderStatus { get; set; } = "Hazırlanıyor";


        public List<OrderItem> Items { get; set; } = new();
    }
}
