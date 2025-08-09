using Microsoft.AspNetCore.Mvc;
using KitapProjesi.MVC.Models;
using System.Text;
using System.Text.Json;

namespace KitapProjesi.MVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        
        public IActionResult Login()
        {
            
            ViewData["PageTitle"] = "Giriş Yap";
            ViewData["Subtitle"] = "Hesabınıza giriş yapın";

            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");

            var loginDto = new
            {
                Username = model.Username,
                Password = model.Password
            };

            var json = JsonSerializer.Serialize(loginDto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("auth/login", content);

            if (response.IsSuccessStatusCode)
            {
                var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseViewModel>();
                
                if (loginResponse?.Token != null && loginResponse.User != null)
                {
                    
                    HttpContext.Session.SetString("JwtToken", loginResponse.Token);
                    HttpContext.Session.SetString("UserRole", loginResponse.User.Role ?? "User");
                    HttpContext.Session.SetString("UserName", loginResponse.User.Username ?? "");
                    HttpContext.Session.SetString("UserId", loginResponse.User.Id.ToString());

                    
                    TempData["SuccessMessage"] = $"Hoş geldiniz, {loginResponse.User.Username}!";

                    
                    if (loginResponse.User.Role == "Admin")
                    {
                        return RedirectToAction("Index", "Admin");
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
            }

            
            TempData["ErrorMessage"] = "Geçersiz kullanıcı adı veya şifre.";
            return View(model);
        }

        
        public IActionResult Register()
        {
            
            ViewData["PageTitle"] = "Kayıt Ol";
            ViewData["Subtitle"] = "Yeni hesap oluşturun";

            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("KitapAPI");

            var registerDto = new
            {
                Username = model.Username,
                Email = model.Email,
                Password = model.Password,
                FirstName = model.FirstName,
                LastName = model.LastName
            };

            var json = JsonSerializer.Serialize(registerDto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("auth/register", content);

            if (response.IsSuccessStatusCode)
            {
                
                TempData["SuccessMessage"] = "Hesabınız başarıyla oluşturuldu. Şimdi giriş yapabilirsiniz.";
                return RedirectToAction("Login");
            }

            
            TempData["ErrorMessage"] = "Kayıt işlemi başarısız oldu. Lütfen tekrar deneyin.";
            return View(model);
        }

        
        [HttpPost]
        public IActionResult Logout()
        {
            
            HttpContext.Session.Clear();

            
            TempData["SuccessMessage"] = "Başarıyla çıkış yaptınız.";

            return RedirectToAction("Index", "Home");
        }
    }
} 