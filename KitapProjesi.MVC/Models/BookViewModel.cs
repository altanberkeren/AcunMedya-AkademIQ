namespace KitapProjesi.MVC.Models
{
    public class BookViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Author { get; set; }
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int StockQuantity { get; set; }
        public string? Description { get; set; }
        public bool HasPhoto { get; set; }
    }
}