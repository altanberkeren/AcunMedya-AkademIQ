using Microsoft.AspNetCore.Mvc;
using KitapProjesi.MVC.Models;
using System.Text;
using System.Text.Json;

namespace KitapProjesi.MVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        
        public IActionResult Index()
        {
            
            var token = HttpContext.Session.GetString("JwtToken");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(token) || userRole != "Admin")
            {
                return RedirectToAction("Login", "Auth");
            }

            
            ViewData["PageTitle"] = "Admin Panel";
            ViewData["Subtitle"] = "Yönetim Paneli";

            return View();
        }

        
        public async Task<IActionResult> Users()
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("admin/users");
            if (response.IsSuccessStatusCode)
            {
                var users = await response.Content.ReadFromJsonAsync<List<UserViewModel>>();
                
                
                ViewBag.TotalUsers = users?.Count ?? 0;
                
                
                ViewData["PageTitle"] = "Kullanıcı Yönetimi";
                ViewData["Subtitle"] = "Tüm kullanıcıları görüntüle ve yönet";

                return View(users);
            }

            return RedirectToAction("Login", "Auth");
        }

        
        public async Task<IActionResult> Orders()
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("admin/orders");
            if (response.IsSuccessStatusCode)
            {
                var orders = await response.Content.ReadFromJsonAsync<List<OrderViewModel>>();
                
                
                ViewBag.TotalOrders = orders?.Count ?? 0;
                ViewBag.TotalRevenue = orders?.Sum(o => o.TotalAmount) ?? 0;
                
                
                ViewData["PageTitle"] = "Sipariş Yönetimi";
                ViewData["Subtitle"] = "Tüm siparişleri görüntüle";

                return View(orders);
            }

            return RedirectToAction("Login", "Auth");
        }

        
        public async Task<IActionResult> Favorites()
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("admin/favorites");
            if (response.IsSuccessStatusCode)
            {
                var favorites = await response.Content.ReadFromJsonAsync<List<FavoriteViewModel>>();
                
                
                ViewBag.TotalFavorites = favorites?.Count ?? 0;
                
                
                ViewData["PageTitle"] = "Favori Yönetimi";
                ViewData["Subtitle"] = "Tüm favorileri görüntüle";

                return View(favorites);
            }

            return RedirectToAction("Login", "Auth");
        }

        
        public async Task<IActionResult> GetOrderDetails(int id)
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"admin/orders/{id}");
            if (response.IsSuccessStatusCode)
            {
                var order = await response.Content.ReadFromJsonAsync<OrderViewModel>();
                return PartialView("_OrderDetails", order);
            }

            return Content("Sipariş detayları yüklenemedi.");
        }

        
        [HttpPost]
        public async Task<IActionResult> RemoveFavorite(int favoriteId)
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.DeleteAsync($"admin/favorites/{favoriteId}");
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Favori başarıyla kaldırıldı.";
            }
            else
            {
                TempData["ErrorMessage"] = "Favori kaldırılırken hata oluştu.";
            }

            return RedirectToAction("Favorites");
        }

        
        [HttpPost]
        public async Task<IActionResult> UpdateUserRole(int userId, string role)
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var updateRoleDto = new { Role = role };
            var json = JsonSerializer.Serialize(updateRoleDto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"admin/users/{userId}/role", content);
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Kullanıcı rolü başarıyla güncellendi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Kullanıcı rolü güncellenirken hata oluştu.";
            }

            return RedirectToAction("Users");
        }

        
        [HttpPost]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.DeleteAsync($"admin/users/{userId}");
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Kullanıcı başarıyla silindi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Kullanıcı silinirken hata oluştu.";
            }

            return RedirectToAction("Users");
        }

        
        public async Task<IActionResult> Books()
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("books");
            if (response.IsSuccessStatusCode)
            {
                var books = await response.Content.ReadFromJsonAsync<List<BookViewModel>>();
                
                
                ViewBag.TotalBooks = books?.Count ?? 0;
                
                
                ViewData["PageTitle"] = "Kitap Yönetimi";
                ViewData["Subtitle"] = "Tüm kitapları görüntüle ve yönet";

                return View(books);
            }

            return RedirectToAction("Login", "Auth");
        }

        
        public async Task<IActionResult> EditBook(int id)
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            
            var bookResponse = await client.GetAsync($"books/{id}");
            if (!bookResponse.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Kitap bulunamadı.";
                return RedirectToAction("Books");
            }

            var bookDetail = await bookResponse.Content.ReadFromJsonAsync<BookDetailDto>();
            var book = new BookViewModel
            {
                Id = bookDetail.Id,
                Title = bookDetail.Title,
                Author = bookDetail.Author,
                Description = bookDetail.Description,
                Price = bookDetail.Price,

                HasPhoto = bookDetail.HasPhoto,
                StockQuantity = bookDetail.StockQuantity,
                CategoryId = bookDetail.CategoryId,
                CategoryName = bookDetail.CategoryName
            };

            
            var categoriesResponse = await client.GetAsync("categories");
            var categories = new List<CategoryViewModel>();
            if (categoriesResponse.IsSuccessStatusCode)
            {
                categories = await categoriesResponse.Content.ReadFromJsonAsync<List<CategoryViewModel>>() ?? new List<CategoryViewModel>();
            }

            ViewBag.Categories = categories;
            ViewData["PageTitle"] = "Kitap Düzenle";
            ViewData["Subtitle"] = $"{book?.Title} kitabını düzenle";

            return View(book);
        }

        
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                var token = HttpContext.Session.GetString("JwtToken");
                if (string.IsNullOrEmpty(token))
                {
                    
                    var defaultCategories = new List<CategoryViewModel>
                    {
                        new CategoryViewModel { Id = 1, Name = "Klasikler", Description = "Klasik edebiyat eserleri" },
                        new CategoryViewModel { Id = 2, Name = "Bilim Kurgu", Description = "Bilim kurgu romanları" },
                        new CategoryViewModel { Id = 3, Name = "Roman", Description = "Roman kategorisi" },
                        new CategoryViewModel { Id = 4, Name = "Tarih", Description = "Tarih kitapları" }
                    };
                    return Json(defaultCategories);
                }

                var client = _httpClientFactory.CreateClient("KitapAPI");
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await client.GetAsync("categories");
                if (response.IsSuccessStatusCode)
                {
                    var categories = await response.Content.ReadFromJsonAsync<List<CategoryViewModel>>();
                    return Json(categories ?? new List<CategoryViewModel>());
                }

                
                var fallbackCategories = new List<CategoryViewModel>
                {
                    new CategoryViewModel { Id = 1, Name = "Klasikler", Description = "Klasik edebiyat eserleri" },
                    new CategoryViewModel { Id = 2, Name = "Bilim Kurgu", Description = "Bilim kurgu romanları" },
                    new CategoryViewModel { Id = 3, Name = "Roman", Description = "Roman kategorisi" },
                    new CategoryViewModel { Id = 4, Name = "Tarih", Description = "Tarih kitapları" }
                };
                return Json(fallbackCategories);
            }
            catch (Exception)
            {
                
                var errorCategories = new List<CategoryViewModel>
                {
                    new CategoryViewModel { Id = 1, Name = "Klasikler", Description = "Klasik edebiyat eserleri" },
                    new CategoryViewModel { Id = 2, Name = "Bilim Kurgu", Description = "Bilim kurgu romanları" }
                };
                return Json(errorCategories);
            }
        }

        
        [HttpPost]
        public async Task<IActionResult> AddBook(string title, string author, int categoryId, decimal price, int stockQuantity, string description, IFormFile imageFile)
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            
            var bookData = new
            {
                Title = title,
                Author = author,
                CategoryId = categoryId,
                Price = price,
                StockQuantity = stockQuantity,
                Description = description
            };

            var json = JsonSerializer.Serialize(bookData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("books", content);
            if (response.IsSuccessStatusCode)
            {
                var createdBook = await response.Content.ReadFromJsonAsync<BookViewModel>();
                
                
                if (imageFile != null && imageFile.Length > 0)
                {
                    var formData = new MultipartFormDataContent();
                    formData.Add(new StreamContent(imageFile.OpenReadStream()), "file", imageFile.FileName);
                    formData.Add(new StringContent(createdBook.Id.ToString()), "bookId");

                    var photoResponse = await client.PostAsync("photos", formData);
                    if (!photoResponse.IsSuccessStatusCode)
                    {
                        TempData["WarningMessage"] = "Kitap eklendi ancak resim yüklenirken hata oluştu.";
                    }
                }

                TempData["SuccessMessage"] = "Kitap başarıyla eklendi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Kitap eklenirken hata oluştu.";
            }

            return RedirectToAction("Books");
        }

        
        [HttpPost]
        public async Task<IActionResult> UpdateBook(int bookId, string title, string author, int categoryId, decimal price, int stockQuantity, string description, IFormFile imageFile)
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            
            var bookData = new
            {
                Title = title,
                Author = author,
                CategoryId = categoryId,
                Price = price,
                StockQuantity = stockQuantity,
                Description = description
            };

            var json = JsonSerializer.Serialize(bookData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"books/{bookId}", content);
            if (response.IsSuccessStatusCode)
            {
                
                if (imageFile != null && imageFile.Length > 0)
                {
                    var formData = new MultipartFormDataContent();
                    formData.Add(new StreamContent(imageFile.OpenReadStream()), "file", imageFile.FileName);
                    formData.Add(new StringContent(bookId.ToString()), "bookId");

                    var photoResponse = await client.PostAsync("photos", formData);
                    if (!photoResponse.IsSuccessStatusCode)
                    {
                        TempData["WarningMessage"] = "Kitap güncellendi ancak resim yüklenirken hata oluştu.";
                    }
                }

                TempData["SuccessMessage"] = "Kitap başarıyla güncellendi.";
                return RedirectToAction("Books");
            }
            else
            {
                TempData["ErrorMessage"] = "Kitap güncellenirken hata oluştu.";
                return RedirectToAction("EditBook", new { id = bookId });
            }
        }

        
        [HttpPost]
        public async Task<IActionResult> DeleteBook(int bookId)
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.DeleteAsync($"books/{bookId}");
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Kitap başarıyla silindi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Kitap silinirken hata oluştu.";
            }

            return RedirectToAction("Books");
        }

        
        public async Task<IActionResult> Categories()
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("categories");
            if (response.IsSuccessStatusCode)
            {
                var categories = await response.Content.ReadFromJsonAsync<List<CategoryViewModel>>();
                
                
                ViewBag.TotalCategories = categories?.Count ?? 0;
                
                
                ViewData["PageTitle"] = "Kategori Yönetimi";
                ViewData["Subtitle"] = "Tüm kategorileri görüntüle ve yönet";

                return View(categories);
            }

            return RedirectToAction("Login", "Auth");
        }

        
        [HttpPost]
        public async Task<IActionResult> AddCategory(string name, string description)
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var categoryData = new
            {
                Name = name,
                Description = description
            };

            var json = JsonSerializer.Serialize(categoryData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("categories", content);
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Kategori başarıyla eklendi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Kategori eklenirken hata oluştu.";
            }

            return RedirectToAction("Categories");
        }

        
        [HttpPost]
        public async Task<IActionResult> UpdateCategory(int categoryId, string name, string description)
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var categoryData = new
            {
                Name = name,
                Description = description
            };

            var json = JsonSerializer.Serialize(categoryData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"categories/{categoryId}", content);
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Kategori başarıyla güncellendi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Kategori güncellenirken hata oluştu.";
            }

            return RedirectToAction("Categories");
        }

        
        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int categoryId)
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.DeleteAsync($"categories/{categoryId}");
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Kategori başarıyla silindi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Kategori silinirken hata oluştu.";
            }

            return RedirectToAction("Categories");
        }

        
        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, string status)
        {
            var token = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var updateStatusDto = new { Status = status };
            var json = JsonSerializer.Serialize(updateStatusDto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"admin/orders/{orderId}/status", content);
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Sipariş durumu başarıyla güncellendi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Sipariş durumu güncellenirken hata oluştu.";
            }

            return RedirectToAction("Orders");
        }
    }
} 