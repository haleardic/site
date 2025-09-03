using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrendSayfam.Data;
using TrendSayfam.Models;
using TrendSayfam.ViewModels;
using Microsoft.AspNetCore.Http;

namespace TrendSayfam.Controllers
{
    public class AdminController : Controller
    {
        private readonly TrendSayfamContext _context;

        public AdminController(TrendSayfamContext context)
        {
            _context = context;
        }

        public IActionResult Login() => View();

        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
                return RedirectToAction("Login");

            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "admin" && password == "567352")
            {
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "Kullanıcı adı veya şifre hatalı.";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("IsAdmin");
            return RedirectToAction("Index", "Home");
        }

        private bool IsAdmin() => HttpContext.Session.GetString("IsAdmin") == "true";

        public IActionResult CreateCategory()
        {
            if (!IsAdmin()) return RedirectToAction("Login");
            return View();
        }

        public IActionResult Orders()
        {
            if (!IsAdmin()) return RedirectToAction("Login");

            var orders = _context.Orders
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders);
        }

        public IActionResult ProductsByGender(string gender)
        {
            if (!IsAdmin()) return RedirectToAction("Login");

            var products = _context.Products
                .Include(p => p.ProductImages)
                .Where(p => p.Gender == gender)
                .ToList();

            ViewBag.Gender = gender;
            return View(products);
        }

        public IActionResult CreateProduct(string gender)
        {
            if (!IsAdmin()) return RedirectToAction("Login");

            ViewBag.Gender = gender;
            ViewBag.Categories = _context.Categories.ToList();

            return View(new ProductCreateViewModel { Gender = gender });
        }

        [HttpPost]
        public IActionResult CreateProduct(ProductCreateViewModel model, List<int> selectedCategoryIds)
        {
            if (!IsAdmin()) return RedirectToAction("Login");

            if (ModelState.IsValid)
            {
                var product = new Product
                {
                    Name = model.Name,
                    Description = model.Description,
                    Price = model.Price,
                    Stock = model.Stock,
                    Gender = model.Gender,
                    Size = model.Size,
                    ImageUrl = model.ImageUrl,
                    ProductCategories = selectedCategoryIds.Select(catId => new ProductCategory
                    {
                        CategoryId = catId
                    }).ToList()
                };

                _context.Products.Add(product);
                _context.SaveChanges();

                return RedirectToAction("ProductsByGender", new { gender = product.Gender });
            }

            ViewBag.Gender = model.Gender;
            return View(model);
        }

        public IActionResult EditProduct(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login");

            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            return View(product);
        }

        [HttpPost]
        public IActionResult EditProduct(Product product)
        {
            if (!IsAdmin()) return RedirectToAction("Login");

            if (ModelState.IsValid)
            {
                var existingProduct = _context.Products.FirstOrDefault(p => p.Id == product.Id);
                if (existingProduct == null) return NotFound();

                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Price = product.Price;
                existingProduct.Stock = product.Stock;
                existingProduct.Size = product.Size;
                existingProduct.Gender = product.Gender;
                existingProduct.ImageUrl = product.ImageUrl;

                _context.SaveChanges();

                return RedirectToAction("ProductsByGender", new { gender = existingProduct.Gender });
            }

            return View(product);
        }

        public IActionResult DeleteProduct(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login");

            var product = _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefault(p => p.Id == id);

            if (product == null) return NotFound();

            foreach (var image in product.ProductImages)
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", image.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _context.Products.Remove(product);
            _context.SaveChanges();
            return RedirectToAction("Dashboard");
        }

        public IActionResult HelpRequests()
        {
            var requests = _context.HelpRequests
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            return View(requests);
        }
    }
}
