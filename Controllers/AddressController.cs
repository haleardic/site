using Microsoft.AspNetCore.Mvc;
using TrendSayfam.Data;
using TrendSayfam.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace TrendSayfam.Controllers
{
    public class AddressController : Controller
    {
        private readonly TrendSayfamContext _context;

        public AddressController(TrendSayfamContext context)
        {
            _context = context;
        }

        // GET: /Address/MyAddresses
        public IActionResult MyAddresses()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("LoginRegister", "Account");

            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return RedirectToAction("LoginRegister", "Account");

            ViewBag.CurrentAddress = user.Address;
            return View(); // Views/Address/MyAddresses.cshtml
        }

        // POST: /Address/UpdateAddress
        [HttpPost]
        public IActionResult UpdateAddress(string newAddress)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || string.IsNullOrWhiteSpace(newAddress))
                return RedirectToAction("MyAddresses");

            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                user.Address = newAddress;
                _context.SaveChanges();
            }

            return RedirectToAction("MyAddresses");
        }
    }
}
