namespace KitapProjesi.MVC.Models
{
    public class LoginResponseViewModel
    {
        public string? Token { get; set; }
        public UserViewModel? User { get; set; }
    }

    public class UserViewModel
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Role { get; set; }
    }
} 