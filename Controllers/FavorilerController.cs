using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrendSayfam.Data;
using TrendSayfam.Models;

namespace TrendSayfam.Controllers
{
    public class FavoriteController : Controller
    {
        private readonly TrendSayfamContext _context;

        public FavoriteController(TrendSayfamContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Toggle(int productId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return Unauthorized();

            // Duplicated entry'yi engellemek için birden fazla sorguya karşı dayanıklı hale getirdik
            var existing = _context.Favorites
                .AsNoTracking()
                .FirstOrDefault(f => f.UserId == userId && f.ProductId == productId);

            if (existing != null)
            {
                _context.Favorites.Remove(new Favorite { Id = existing.Id });
                _context.SaveChanges();

                var referer = Request.Headers["Referer"].ToString();
                if (!string.IsNullOrEmpty(referer) && referer.Contains("/Favorite"))
                {
                    return RedirectToAction("Index", "Favorite");
                }

                return Ok(new { status = "ok", action = "removed" });
            }
            else
            {
                // Bu noktada tekrar kontrol yapıyoruz, eşzamanlılık sorunlarını engellemek için
                bool alreadyExists = _context.Favorites
                    .Any(f => f.UserId == userId && f.ProductId == productId);

                if (!alreadyExists)
                {
                    _context.Favorites.Add(new Favorite
                    {
                        UserId = userId.Value,
                        ProductId = productId
                    });
                    _context.SaveChanges();
                }

                return Ok(new { status = "ok", action = "added" });
            }
        }

        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var favorites = _context.Favorites
                .Include(f => f.Product)
                .Where(f => f.UserId == userId)
                .ToList();

            return View(favorites);
        }
    }
}
