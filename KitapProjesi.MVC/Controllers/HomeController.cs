using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using KitapProjesi.MVC.Models;
using System.Net.Http.Json; 

namespace KitapProjesi.MVC.Controllers;

public class HomeController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public HomeController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> Index()
    {
        
        var client = _httpClientFactory.CreateClient("KitapAPI");
        var response = await client.GetAsync("books");

        List<BookViewModel> books = new();

        if (response.IsSuccessStatusCode)
        {
            books = await response.Content.ReadFromJsonAsync<List<BookViewModel>>() ?? new List<BookViewModel>();
        }

        return View(books);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult About()
    {
        
        ViewBag.CompanyName = "KitapDünyası";
        ViewBag.FoundedYear = "2025";
        ViewBag.Mission = "En kaliteli kitapları en uygun fiyatlarla sunmak";

        
        ViewData["PageTitle"] = "Hakkımızda";
        ViewData["Vision"] = "Türkiye'nin en güvenilir kitap satış platformu olmak";

        return View();
    }

    public IActionResult Contact()
    {
        
        ViewBag.Email = "info@kitapdukkani.com";
        ViewBag.Phone = "+90 212 555 0123";
        ViewBag.Address = "İstanbul, Türkiye";

        
        ViewData["PageTitle"] = "İletişim";
        ViewData["WorkingHours"] = "Pazartesi - Cuma: 09:00 - 18:00";

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}