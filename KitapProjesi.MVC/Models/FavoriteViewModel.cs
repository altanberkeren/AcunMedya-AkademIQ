namespace KitapProjesi.MVC.Models
{
    public class FavoriteViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public int BookId { get; set; }
        public string? BookTitle { get; set; }
        public DateTime AddedDate { get; set; }
    }
} 