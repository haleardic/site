using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrendSayfam.Data;
using TrendSayfam.Models;

namespace TrendSayfam.Controllers
{
    public class ProductController : Controller
    {
        private readonly TrendSayfamContext _context;

        public ProductController(TrendSayfamContext context)
        {
            _context = context;
        }

        private bool IsAdmin() => HttpContext.Session.GetString("IsAdmin") == "true";

        public IActionResult Index()
        {
            var products = _context.Products
                .Include(p => p.ProductCategories)
                .ThenInclude(pc => pc.Category)
                .ToList();

            ViewBag.IsAdmin = IsAdmin();
            return View(products);
        }

        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product, List<int> selectedCategoryIds)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            if (ModelState.IsValid)
            {
                product.ProductCategories = selectedCategoryIds.Select(catId => new ProductCategory
                {
                    CategoryId = catId,
                    Product = product
                }).ToList();

                _context.Products.Add(product);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }

        public IActionResult Edit(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            var product = _context.Products
                .Include(p => p.ProductCategories)
                .FirstOrDefault(p => p.Id == id);

            if (product == null) return NotFound();

            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.SelectedCategoryIds = product.ProductCategories.Select(pc => pc.CategoryId).ToList();
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product, List<int> selectedCategoryIds)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            if (ModelState.IsValid)
            {
                var existingProduct = _context.Products
                    .Include(p => p.ProductCategories)
                    .FirstOrDefault(p => p.Id == product.Id);

                if (existingProduct == null) return NotFound();

                _context.Entry(existingProduct).CurrentValues.SetValues(product);

                existingProduct.ProductCategories.Clear();
                foreach (var catId in selectedCategoryIds)
                {
                    existingProduct.ProductCategories.Add(new ProductCategory
                    {
                        CategoryId = catId,
                        ProductId = product.Id
                    });
                }

                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.SelectedCategoryIds = selectedCategoryIds;
            return View(product);
        }

        public IActionResult Delete(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            var product = _context.Products
                .Include(p => p.ProductCategories)
                .FirstOrDefault(p => p.Id == id);

            if (product == null) return NotFound();

            _context.Products.Remove(product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AddToFavorites(int productId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var alreadyExists = _context.Favorites.Any(f => f.UserId == userId && f.ProductId == productId);
            if (!alreadyExists)
            {
                _context.Favorites.Add(new Favorite
                {
                    UserId = userId.Value,
                    ProductId = productId
                });
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Gender(string gender)
        {
            var products = _context.Products
                .Include(p => p.ProductCategories)
                .ThenInclude(pc => pc.Category)
                .Where(p => p.Gender == gender)
                .ToList();

            ViewBag.SelectedGender = gender;
            return View("Index", products);
        }
    }
}
