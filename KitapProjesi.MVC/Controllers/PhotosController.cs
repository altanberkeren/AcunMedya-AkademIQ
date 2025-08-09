using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace KitapProjesi.MVC.Controllers
{
    public class PhotosController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public PhotosController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        
        public async Task<IActionResult> GetBookPhoto(int bookId)
        {
            var client = _httpClientFactory.CreateClient("KitapAPI");
            var response = await client.GetAsync($"photos/book/{bookId}");
            
            if (response.IsSuccessStatusCode)
            {
                var imageData = await response.Content.ReadAsByteArrayAsync();
                var contentType = response.Content.Headers.ContentType?.ToString() ?? "image/jpeg";
                
                return File(imageData, contentType);
            }
            
            return NotFound();
        }
    }
} 