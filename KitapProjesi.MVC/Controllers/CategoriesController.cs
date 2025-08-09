using Microsoft.AspNetCore.Mvc;
using KitapProjesi.MVC.Models;
using System.Net.Http.Json;

namespace KitapProjesi.MVC.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CategoriesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("KitapAPI");
            var response = await client.GetAsync("categories");

            List<CategoryViewModel> categories = new();

            if (response.IsSuccessStatusCode)
            {
                categories = await response.Content.ReadFromJsonAsync<List<CategoryViewModel>>() ?? new List<CategoryViewModel>();
            }

            
            ViewBag.TotalCategories = categories.Count;
            ViewBag.Message = "Kategorilerimizi keşfedin";

            
            ViewData["PageTitle"] = "Kategoriler";
            ViewData["Subtitle"] = "Kitap kategorileri";

            return View(categories);
        }

        
        public async Task<IActionResult> Details(int id)
        {
            var client = _httpClientFactory.CreateClient("KitapAPI");
            var response = await client.GetAsync($"categories/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var category = await response.Content.ReadFromJsonAsync<CategoryViewModel>();

            if (category == null)
            {
                return NotFound();
            }

            
            var booksResponse = await client.GetAsync("books");
            List<BookViewModel> allBooks = new();

            if (booksResponse.IsSuccessStatusCode)
            {
                allBooks = await booksResponse.Content.ReadFromJsonAsync<List<BookViewModel>>() ?? new List<BookViewModel>();
            }

            var categoryBooks = allBooks.Where(b => b.CategoryId == id).ToList();

            
            ViewBag.CategoryId = category.Id;
            ViewBag.BookCount = categoryBooks.Count;

            
            ViewData["PageTitle"] = category.Name;
            ViewData["CategoryDescription"] = category.Description;

            
            TempData["LastViewedCategory"] = category.Name;

            
            ViewBag.CategoryBooks = categoryBooks;

            return View(category);
        }
    }
} 