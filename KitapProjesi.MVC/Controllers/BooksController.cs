using Microsoft.AspNetCore.Mvc;
using KitapProjesi.MVC.Models;
using System.Net.Http.Json;
using System.Linq;
using System.Text.Json;

namespace KitapProjesi.MVC.Controllers
{
    public class BooksController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BooksController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        
        public async Task<IActionResult> Index()
        {
            try
            {
                
                var client = _httpClientFactory.CreateClient("KitapAPI");
                var response = await client.GetAsync("books");

                List<BookViewModel> books = new();

                if (response.IsSuccessStatusCode)
                {
                    var bookDtos = await response.Content.ReadFromJsonAsync<List<BookSummaryDto>>();
                    
                    if (bookDtos != null)
                    {
                        
                        books = bookDtos.Select(dto => new BookViewModel
                        {
                            Id = dto.Id,
                            Title = dto.Title ?? "",
                            Author = dto.Author ?? "",
                            Description = dto.Description ?? "",
                            Price = dto.Price,

                            HasPhoto = dto.HasPhoto,
                            StockQuantity = dto.StockQuantity,
                            CategoryId = dto.CategoryId,
                            CategoryName = dto.CategoryName ?? ""
                        }).ToList();
                    }
                }
                else
                {
                    
                    books = new List<BookViewModel>();
                }

                
                ViewBag.TotalBooks = books.Count;
                ViewBag.Message = "Tüm kitaplarımızı keşfedin";

                
                ViewData["PageTitle"] = "Kitaplar";
                ViewData["Subtitle"] = "En yeni ve en popüler kitaplar";

                return View(books);
            }
            catch (Exception)
            {
                
                ViewBag.TotalBooks = 0;
                ViewBag.Message = "Kitaplar yüklenirken bir hata oluştu";
                ViewData["PageTitle"] = "Kitaplar";
                ViewData["Subtitle"] = "En yeni ve en popüler kitaplar";
                
                return View(new List<BookViewModel>());
            }
        }

        
        [HttpGet]
        public async Task<IActionResult> Search(string q)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(q) || q.Length < 4)
                {
                    return Json(new List<object>());
                }

                var client = _httpClientFactory.CreateClient("KitapAPI");
                var response = await client.GetAsync("books");

                if (response.IsSuccessStatusCode)
                {
                    var bookDtos = await response.Content.ReadFromJsonAsync<List<BookSummaryDto>>();
                    
                    if (bookDtos != null)
                    {
                        var searchTerm = q.ToLower();
                        var searchResults = bookDtos
                            .Where(b => 
                                (b.Title?.ToLower().Contains(searchTerm) == true) ||
                                (b.Author?.ToLower().Contains(searchTerm) == true) ||
                                (b.CategoryName?.ToLower().Contains(searchTerm) == true))
                            .Take(5)
                            .Select(dto => new
                            {
                                id = dto.Id,
                                title = dto.Title ?? "",
                                author = dto.Author ?? "",
                                price = dto.Price.ToString("C"),
                                category = dto.CategoryName ?? ""
                            })
                            .ToList();

                        return Json(searchResults);
                    }
                }

                return Json(new List<object>());
            }
            catch (Exception)
            {
                return Json(new List<object>());
            }
        }

        
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                
                var client = _httpClientFactory.CreateClient("KitapAPI");
                var response = await client.GetAsync($"books/{id}");

                if (!response.IsSuccessStatusCode)
                {
                    return NotFound();
                }

                var bookDto = await response.Content.ReadFromJsonAsync<BookDetailDto>();

                if (bookDto == null)
                {
                    return NotFound();
                }

                
                var book = new BookViewModel
                {
                    Id = bookDto.Id,
                    Title = bookDto.Title ?? "",
                    Author = bookDto.Author ?? "",
                    Description = bookDto.Description ?? "",
                    Price = bookDto.Price,

                    HasPhoto = bookDto.HasPhoto,
                    StockQuantity = bookDto.StockQuantity,
                    CategoryId = bookDto.CategoryId,
                    CategoryName = bookDto.CategoryName ?? ""
                };

                
                ViewBag.BookId = book.Id;
                ViewBag.CategoryName = book.CategoryName;

                
                ViewData["PageTitle"] = book.Title;
                ViewData["Author"] = book.Author;

                
                TempData["LastViewedBook"] = book.Title;

                return View(book);
            }
            catch (Exception)
            {
                return NotFound();
            }
        }
    }
} 