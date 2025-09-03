using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using TrendSayfam.Data;
using TrendSayfam.Models;

namespace TrendSayfam.Controllers
{
    public class CartController : Controller
    {
        private readonly TrendSayfamContext _context;

        public CartController(TrendSayfamContext context)
        {
            _context = context;
        }

        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(cartJson))
                return new List<CartItem>();

            return JsonConvert.DeserializeObject<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart) =>
            HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));

        public IActionResult Index()
        {
            var cart = GetCart();

            foreach (var item in cart)
            {
                item.Product = _context.Products.FirstOrDefault(p => p.Id == item.ProductId);
            }

            return View(cart);
        }

        [HttpPost]
        public IActionResult AddToCart(int productId, string selectedSize)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null || product.Stock <= 0)
                return RedirectToAction("Index");

            var cart = GetCart();

            var item = cart.FirstOrDefault(i => i.ProductId == productId && i.SelectedSize == selectedSize);

            if (item != null)
            {
                if (item.Quantity < product.Stock)
                {
                    item.Quantity++;
                }
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = productId,
                    Quantity = 1,
                    SelectedSize = selectedSize
                });
            }

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remove(int productId, string selectedSize)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.ProductId == productId && i.SelectedSize == selectedSize);

            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int productId, string selectedSize, int change)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.ProductId == productId && i.SelectedSize == selectedSize);

            if (item != null)
            {
                var product = _context.Products.FirstOrDefault(p => p.Id == productId);
                if (product == null) return RedirectToAction("Index");

                item.Quantity += change;

                if (item.Quantity > product.Stock)
                    item.Quantity = product.Stock;

                if (item.Quantity <= 0)
                    cart.Remove(item);

                SaveCart(cart);
            }

            return RedirectToAction("Index");
        }
    }
}
