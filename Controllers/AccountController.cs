using Microsoft.AspNetCore.Mvc;
using TrendSayfam.Models;
using TrendSayfam.Data;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace TrendSayfam.Controllers
{
    public class AccountController : Controller
    {
        private readonly TrendSayfamContext _context;

        public AccountController(TrendSayfamContext context)
        {
            _context = context;
        }

        // Giriş/Kayıt Sayfası
        public IActionResult LoginRegister()
        {
            return View(); // Views/Account/LoginRegister.cshtml
        }

        // Giriş ve Kayıt POST işlemi
       [HttpPost]
public IActionResult LoginRegister(string username, string password, string isRegister)
{
    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
    {
        ViewBag.Error = "Kullanıcı adı ve şifre gereklidir.";
        return View();
    }

    if (isRegister == "true")
    {
        if (_context.Users.Any(u => u.Username == username))
        {
            ViewBag.Error = "Bu kullanıcı adı zaten alınmış.";
            return View();
        }

        // TEST için geçici veriler giriyoruz
        var newUser = new User
        {
            Username = username,
            Password = password,
            Email = "test@mail.com",
            Phone = "5551112233",
            Address = "Deneme Mahallesi 123"
        };

        _context.Users.Add(newUser);
        _context.SaveChanges();

        TempData["Message"] = "Kayıt başarılı. Giriş yapabilirsiniz.";
        return RedirectToAction("LoginRegister");
    }
    else
    {
        var user = _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
        if (user != null)
        {
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.Username);
            TempData["Message"] = "Giriş başarılı!";
            return RedirectToAction("Index", "Home");
        }

        ViewBag.Error = "Geçersiz kullanıcı adı veya şifre.";
        return View();
    }
}

        // Çıkış işlemi
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Tüm session'ları temizle
            return RedirectToAction("Index", "Home");
        }

        // Kullanıcı kontrol paneli
        public IActionResult Dashboard()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("LoginRegister");

            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            return View(user); // Views/Account/Dashboard.cshtml
        }

        // Profil güncelleme
        [HttpPost]
        public IActionResult UpdateProfile(string username, string email, string phone, string password)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("LoginRegister");

            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                user.Username = username;
                user.Email = email;
                user.Phone = phone;

                if (!string.IsNullOrWhiteSpace(password))
                    user.Password = password;

                _context.SaveChanges();

                HttpContext.Session.SetString("UserName", username); // Session güncellensin
                TempData["Message"] = "Profil başarıyla güncellendi.";
            }

            return RedirectToAction("Dashboard");
        }

        // Siparişlerim
        public IActionResult MyOrders()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("LoginRegister");

            var orders = _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders); // Views/Account/MyOrders.cshtml
        }

        // Adreslerim
        public IActionResult MyAddresses()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("LoginRegister");

            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            ViewBag.Address = user?.Address;
            return View(); // Views/Account/MyAddresses.cshtml
        }

        // Yeni adres ekleme
        [HttpPost]
        public IActionResult AddAddress(string newAddress)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId != null && !string.IsNullOrWhiteSpace(newAddress))
            {
                var user = _context.Users.FirstOrDefault(u => u.Id == userId);
                if (user != null)
                {
                    user.Address = newAddress;
                    _context.SaveChanges();
                }
            }

            return RedirectToAction("MyAddresses");
        }
        [HttpGet]
public IActionResult Help()
{
    return View(); // Views/Account/Help.cshtml
}

[HttpPost]
public IActionResult SubmitHelpRequest(HelpRequest request)
{
    if (ModelState.IsValid)
    {
        _context.HelpRequests.Add(request);
        _context.SaveChanges();
        TempData["Message"] = "Yardım talebiniz başarıyla gönderildi.";
    }

    return RedirectToAction("Help");
}

    }
}
