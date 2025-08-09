using Microsoft.AspNetCore.Mvc;
using KitapProjesi.MVC.Models;
using System.Text.Json;
using System.Text;

namespace KitapProjesi.MVC.Controllers
{
    public class CartController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CartController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        
        public IActionResult Index()
        {
            var cartItems = GetCartItems();
            
            
            ViewBag.TotalItems = cartItems.Count;
            ViewBag.TotalAmount = cartItems.Sum(item => item.Price * item.Quantity);
            
            
            ViewData["PageTitle"] = "Sepetim";
            ViewData["Subtitle"] = "Alışveriş sepetiniz";

            return View(cartItems);
        }

        
        [HttpPost]
        public async Task<IActionResult> AddToCart(int bookId, int quantity = 1)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("KitapAPI");
                var response = await client.GetAsync($"books/{bookId}");

                if (response.IsSuccessStatusCode)
                {
                    var book = await response.Content.ReadFromJsonAsync<BookViewModel>();
                    if (book != null)
                    {
                        var cartItems = GetCartItems();
                        var existingItem = cartItems.FirstOrDefault(item => item.Id == bookId);

                        if (existingItem != null)
                        {
                            existingItem.Quantity += quantity;
                        }
                        else
                        {
                            cartItems.Add(new CartItemViewModel
                            {
                                Id = book.Id,
                                Title = book.Title,
                                Author = book.Author,
                                Price = book.Price,
        
                                Quantity = quantity
                            });
                        }

                        SaveCartItems(cartItems);

                        
                        TempData["SuccessMessage"] = $"{book.Title} sepete eklendi!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Kitap bilgileri alınamadı.";
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = $"API hatası: {response.StatusCode} - {response.ReasonPhrase}";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Bağlantı hatası: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        
        [HttpPost]
        public IActionResult RemoveFromCart(int bookId)
        {
            var cartItems = GetCartItems();
            var itemToRemove = cartItems.FirstOrDefault(item => item.Id == bookId);

            if (itemToRemove != null)
            {
                cartItems.Remove(itemToRemove);
                SaveCartItems(cartItems);
                TempData["SuccessMessage"] = $"{itemToRemove.Title} sepetten kaldırıldı!";
            }

            return RedirectToAction("Index");
        }

        
        [HttpPost]
        public IActionResult UpdateQuantity(int bookId, int quantity)
        {
            var cartItems = GetCartItems();
            var item = cartItems.FirstOrDefault(item => item.Id == bookId);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cartItems.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
                SaveCartItems(cartItems);
            }

            return RedirectToAction("Index");
        }

        
        public IActionResult Checkout()
        {
            var cartItems = GetCartItems();
            
            if (!cartItems.Any())
            {
                TempData["ErrorMessage"] = "Sepetiniz boş!";
                return RedirectToAction("Index");
            }

            
            ViewBag.TotalAmount = cartItems.Sum(item => item.Price * item.Quantity);
            ViewBag.TotalItems = cartItems.Count;
            
            
            ViewData["PageTitle"] = "Ödeme";
            ViewData["Subtitle"] = "Sipariş bilgilerinizi girin";

            return View(cartItems);
        }

        
        [HttpPost]
        public async Task<IActionResult> CompleteOrder(string customerName, string customerEmail, string shippingAddress)
        {
            var cartItems = GetCartItems();
            
            if (!cartItems.Any())
            {
                TempData["ErrorMessage"] = "Sepetiniz boş!";
                return RedirectToAction("Index");
            }

            try
            {
                
                var token = HttpContext.Session.GetString("JwtToken");
                if (string.IsNullOrEmpty(token))
                {
                    TempData["ErrorMessage"] = "Sipariş vermek için giriş yapmalısınız!";
                    return RedirectToAction("Login", "Auth");
                }

                var client = _httpClientFactory.CreateClient("KitapAPI");
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                
                var orderData = new
                {
                    ShippingAddress = shippingAddress,
                    PaymentMethod = "Kredi Kartı", 
                    OrderItems = cartItems.Select(item => new
                    {
                        BookId = item.Id,
                        Quantity = item.Quantity
                    }).ToList()
                };

                var json = System.Text.Json.JsonSerializer.Serialize(orderData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("orders", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var orderResult = await response.Content.ReadFromJsonAsync<OrderResult>();
                    
                    
                    SaveCartItems(new List<CartItemViewModel>());

                    
                    TempData["SuccessMessage"] = "Siparişiniz başarıyla tamamlandı!";
                    TempData["OrderDetails"] = $"Sipariş No: {orderResult?.Id}, Toplam: {cartItems.Sum(item => item.Price * item.Quantity):C}";

                    return RedirectToAction("OrderComplete");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    TempData["ErrorMessage"] = $"Sipariş oluşturulurken hata: {errorContent}";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Bağlantı hatası: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        
        private class OrderResult
        {
            public int Id { get; set; }
            public decimal TotalAmount { get; set; }
        }

        
        public IActionResult OrderComplete()
        {
            
            ViewData["PageTitle"] = "Sipariş Tamamlandı";
            ViewData["Subtitle"] = "Siparişiniz başarıyla oluşturuldu";

            return View();
        }

        private List<CartItemViewModel> GetCartItems()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(cartJson))
                return new List<CartItemViewModel>();

            return JsonSerializer.Deserialize<List<CartItemViewModel>>(cartJson) ?? new List<CartItemViewModel>();
        }

        private void SaveCartItems(List<CartItemViewModel> cartItems)
        {
            var cartJson = JsonSerializer.Serialize(cartItems);
            HttpContext.Session.SetString("Cart", cartJson);
        }
    }
} 