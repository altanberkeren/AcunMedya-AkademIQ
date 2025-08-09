namespace KitapProjesi.MVC.Models
{
    public class CartItemViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Author { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => Price * Quantity;
        public bool HasPhoto { get; set; }
    }
} 