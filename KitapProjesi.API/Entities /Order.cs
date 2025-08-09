using System.Collections.Generic;

namespace KitapProjesi.API.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Status { get; set; } 
        public string? ShippingAddress { get; set; }
        public string? PaymentMethod { get; set; }

        
        public User? User { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
} 