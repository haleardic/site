using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using TrendSayfam.Data;
using TrendSayfam.Models;

namespace TrendSayfam.Controllers
{
    public class OrderController : Controller
    {
        private readonly TrendSayfamContext _context;

        public OrderController(TrendSayfamContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("LoginRegister", "Account");

            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
                return RedirectToAction("LoginRegister", "Account");

            var model = new OrderViewModel
            {
                FullName = user.Username,
                Email = user.Email,
                Phone = user.Phone,
                AddressList = new List<string> { user.Address } // Dilersen birden fazla adres için geliştirebilirsin
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Checkout(OrderViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("LoginRegister", "Account");

            if (!ModelState.IsValid)
                return View(model);

            var cartJson = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(cartJson))
                return RedirectToAction("Index", "Cart");

            var cart = JsonConvert.DeserializeObject<List<CartItem>>(cartJson);
            if (cart == null || !cart.Any())
                return RedirectToAction("Index", "Cart");

            var finalAddress = !string.IsNullOrWhiteSpace(model.NewAddress) ? model.NewAddress : model.SelectedAddress;

            var order = new Order
            {
                FullName = model.FullName,
                Email = model.Email,
                Phone = model.Phone,
                Address = finalAddress,
                CardNumber = model.CardNumber,
                CardHolder = model.CardHolder,
                ExpiryDate = model.ExpiryDate,
                CVC = model.CVC,
                CreatedAt = DateTime.UtcNow,
                UserId = userId,
                Items = cart.Select(c => new OrderItem
                {
                    ProductId = c.ProductId,
                    Quantity = c.Quantity,
                    SelectedSize = c.SelectedSize,
                    UnitPrice = _context.Products.FirstOrDefault(p => p.Id == c.ProductId)?.Price ?? 0
                }).ToList()
            };

            _context.Orders.Add(order);

            foreach (var item in cart)
            {
                var product = _context.Products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product != null)
                {
                    product.Stock -= item.Quantity;
                    if (product.Stock < 0)
                        product.Stock = 0;
                }
            }

            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user != null && !string.IsNullOrWhiteSpace(model.NewAddress))
            {
                user.Address = model.NewAddress;
            }

            _context.SaveChanges();
            HttpContext.Session.Remove("Cart");

            return RedirectToAction("CheckoutSuccess");
        }

        public IActionResult CheckoutSuccess()
        {
            return View(); // Views/Order/CheckoutSuccess.cshtml
        }

        public IActionResult MyOrders()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("LoginRegister", "Account");

            var orders = _context.Orders
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders); // Views/Order/MyOrders.cshtml
        }
        public IActionResult Edit(int id)
{
    var userId = HttpContext.Session.GetInt32("UserId");
    if (userId == null) return RedirectToAction("LoginRegister", "Account");

    var order = _context.Orders
        .Include(o => o.Items)
        .ThenInclude(i => i.Product)
        .FirstOrDefault(o => o.Id == id && o.UserId == userId);

    if (order == null)
        return NotFound();

    return View(order); // Views/Order/Edit.cshtml
}

[HttpPost]
public IActionResult Cancel(int id)
{
    var userId = HttpContext.Session.GetInt32("UserId");
    if (userId == null) return RedirectToAction("LoginRegister", "Account");

    var order = _context.Orders.FirstOrDefault(o => o.Id == id && o.UserId == userId);
    if (order != null)
    {
        _context.Orders.Remove(order);
        _context.SaveChanges();
    }

    return RedirectToAction("MyOrders");
}

    }
}
