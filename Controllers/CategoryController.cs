using Microsoft.AspNetCore.Mvc;
using TrendSayfam.Data;
using TrendSayfam.Models;

namespace TrendSayfam.Controllers
{
    public class CategoryController : Controller
    {
        private readonly TrendSayfamContext _context;

        public CategoryController(TrendSayfamContext context)
        {
            _context = context;
        }

        private bool IsAdmin() => HttpContext.Session.GetString("IsAdmin") == "true";

        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Category category)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            if (ModelState.IsValid)
            {
                _context.Categories.Add(category);
                _context.SaveChanges();
                return RedirectToAction("Index", "Product"); // Ürün listesine dön
            }

            return View(category);
        }
    }
}
