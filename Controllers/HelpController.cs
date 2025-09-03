using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using TrendSayfam.Data;
using TrendSayfam.Models;
using System;
using System.Linq;

namespace TrendSayfam.Controllers
{
    public class HelpController : Controller
    {
        private readonly TrendSayfamContext _context;

        public HelpController(TrendSayfamContext context)
        {
            _context = context;
        }

        // Yardım formu sayfası
        public IActionResult HelpForm()
        {
            return View(); // Views/Help/HelpForm.cshtml
        }

        // Yardım formu gönderimi
        [HttpPost]
        public IActionResult SubmitHelpForm(string email, string orderNumber, string subject, string message)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(message))
            {
                TempData["Error"] = "Lütfen gerekli tüm alanları doldurun.";
                return RedirectToAction("HelpForm");
            }

            var helpRequest = new HelpRequest
            {
                Email = email,
                OrderNumber = orderNumber,
                Subject = subject,
                Message = message,
                CreatedAt = DateTime.UtcNow

            };

            _context.HelpRequests.Add(helpRequest);
            _context.SaveChanges();

            TempData["Success"] = "Yardım talebiniz iletildi. En kısa sürede dönüş yapılacaktır.";
            return RedirectToAction("HelpForm");
        }

        // Admin panelinde yardım taleplerini listeleme
        public IActionResult AdminHelpRequests()
        {
            var helpRequests = _context.HelpRequests
                .OrderByDescending(hr => hr.CreatedAt)
                .ToList();

            return View(helpRequests); // Views/Help/AdminHelpRequests.cshtml
        }
    }
}
