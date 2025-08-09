using System.Collections.Generic;

namespace KitapProjesi.API.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Role { get; set; } 
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }

        
        public List<Order> Orders { get; set; } = new List<Order>();
        public List<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
} 