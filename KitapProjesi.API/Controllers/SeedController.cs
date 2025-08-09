using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KitapProjesi.API.Data;
using KitapProjesi.API.Entities;

namespace KitapProjesi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeedController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SeedController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpPost("create-test-data")]
        public async Task<IActionResult> CreateTestData()
        {
            var results = new List<string>();

            
            var categories = new List<Category>
            {
                new Category { Name = "Roman" },
                new Category { Name = "Bilim Kurgu" },
                new Category { Name = "Tarih" },
                new Category { Name = "Bilim" }
            };

            foreach (var category in categories)
            {
                var existingCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Name == category.Name);
                if (existingCategory == null)
                {
                    _context.Categories.Add(category);
                    results.Add($"Kategori '{category.Name}' oluşturuldu.");
                }
                else
                {
                    results.Add($"Kategori '{category.Name}' zaten mevcut.");
                }
            }

            await _context.SaveChangesAsync();

            
            var romanCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Name == "Roman");
            var bilimKurguCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Name == "Bilim Kurgu");

            if (romanCategory != null)
            {
                var books = new List<Book>
                {
                    new Book
                    {
                        Title = "Suç ve Ceza",
                        Author = "Fyodor Dostoyevski",
                        Description = "Rus edebiyatının başyapıtlarından biri olan bu roman, psikolojik gerilim ve ahlaki sorgulama temalarını işler.",
                        Price = 45.50m,
                        StockQuantity = 10,
                        CategoryId = romanCategory.Id
                    },
                    new Book
                    {
                        Title = "1984",
                        Author = "George Orwell",
                        Description = "Distopik bir gelecek tasarımı sunan bu roman, totaliter rejimlerin tehlikelerini gözler önüne serer.",
                        Price = 35.00m,
                        StockQuantity = 15,
                        CategoryId = romanCategory.Id
                    }
                };

                foreach (var book in books)
                {
                    var existingBook = await _context.Books.FirstOrDefaultAsync(b => b.Title == book.Title);
                    if (existingBook == null)
                    {
                        _context.Books.Add(book);
                        results.Add($"Kitap '{book.Title}' oluşturuldu.");
                    }
                    else
                    {
                        results.Add($"Kitap '{book.Title}' zaten mevcut.");
                    }
                }
            }

            if (bilimKurguCategory != null)
            {
                var sciFiBooks = new List<Book>
                {
                    new Book
                    {
                        Title = "Dune",
                        Author = "Frank Herbert",
                        Description = "Bilim kurgu edebiyatının en önemli eserlerinden biri olan Dune, karmaşık bir evren tasarımı sunar.",
                        Price = 55.00m,
                        StockQuantity = 8,
                        CategoryId = bilimKurguCategory.Id
                    }
                };

                foreach (var book in sciFiBooks)
                {
                    var existingBook = await _context.Books.FirstOrDefaultAsync(b => b.Title == book.Title);
                    if (existingBook == null)
                    {
                        _context.Books.Add(book);
                        results.Add($"Kitap '{book.Title}' oluşturuldu.");
                    }
                    else
                    {
                        results.Add($"Kitap '{book.Title}' zaten mevcut.");
                    }
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new { messages = results });
        }

        
        [HttpPost("create-admin")]
        public async Task<IActionResult> CreateAdminUser()
        {
            
            var existingAdmin = await _context.Users.FirstOrDefaultAsync(u => u.Username == "admin");
            if (existingAdmin != null)
            {
                return Ok(new { message = "Admin kullanıcısı zaten mevcut." });
            }

            
            var adminUser = new User
            {
                Username = "admin",
                Email = "admin@kitapprojesi.com",
                Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                FirstName = "Admin",
                LastName = "User",
                Role = "Admin"
            };

            _context.Users.Add(adminUser);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Admin kullanıcısı başarıyla oluşturuldu. Kullanıcı adı: admin, Şifre: admin123" });
        }

        
        [HttpPost("create-user")]
        public async Task<IActionResult> CreateRegularUser()
        {
            
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == "user");
            if (existingUser != null)
            {
                return Ok(new { message = "Normal kullanıcı zaten mevcut." });
            }

            
            var regularUser = new User
            {
                Username = "user",
                Email = "user@kitapprojesi.com",
                Password = BCrypt.Net.BCrypt.HashPassword("user123"),
                FirstName = "Regular",
                LastName = "User",
                Role = "User"
            };

            _context.Users.Add(regularUser);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Normal kullanıcı başarıyla oluşturuldu. Kullanıcı adı: user, Şifre: user123" });
        }

        
        [HttpPost("create-all-users")]
        public async Task<IActionResult> CreateAllUsers()
        {
            var results = new List<string>();

            
            var existingAdmin = await _context.Users.FirstOrDefaultAsync(u => u.Username == "admin");
            if (existingAdmin == null)
            {
                var adminUser = new User
                {
                    Username = "admin",
                    Email = "admin@kitapprojesi.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    FirstName = "Admin",
                    LastName = "User",
                    Role = "Admin"
                };

                _context.Users.Add(adminUser);
                results.Add("Admin kullanıcısı başarıyla oluşturuldu. Kullanıcı adı: admin, Şifre: admin123");
            }
            else
            {
                results.Add("Admin kullanıcısı zaten mevcut.");
            }

            
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == "user");
            if (existingUser == null)
            {
                var regularUser = new User
                {
                    Username = "user",
                    Email = "user@kitapprojesi.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("user123"),
                    FirstName = "Regular",
                    LastName = "User",
                    Role = "User"
                };

                _context.Users.Add(regularUser);
                results.Add("Normal kullanıcı başarıyla oluşturuldu. Kullanıcı adı: user, Şifre: user123");
            }
            else
            {
                results.Add("Normal kullanıcı zaten mevcut.");
            }

            await _context.SaveChangesAsync();

            return Ok(new { messages = results });
        }

        

    }
} 