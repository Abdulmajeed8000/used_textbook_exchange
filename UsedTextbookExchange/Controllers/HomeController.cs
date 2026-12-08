using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsedTextbookExchange.Models;

namespace UsedTextbookExchange.Controllers
{
    public class HomeController : SellerSessionController
    {
        public HomeController(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IActionResult> Index(string? searchBook)
        {
            await GetLoggedInEmail();

            string? sellerName = HttpContext.Session.GetString("SellerName");
            if (sellerName != null)
            {
                SetCookies("userName", sellerName);
            }
            else
            {
                SetCookies("userName", "guest");
            }
            SetCookies("browserName", Request.Headers["User-Agent"].ToString());

            ViewBag.SearchBook = searchBook;
            if (string.IsNullOrEmpty(searchBook))
            {
                return View(await _context.Book.ToListAsync());
            }

            var results = await _context.Book
                .Where(b => b.Title.Contains(searchBook) || b.CourseCode.Contains(searchBook))
                .ToListAsync();
            return View(results);
        }

        public async Task<IActionResult> About()
        {
            await GetLoggedInEmail();
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}