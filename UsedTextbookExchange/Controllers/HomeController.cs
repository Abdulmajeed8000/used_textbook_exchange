using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsedTextbookExchange.Models;

namespace UsedTextbookExchange.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchBook)
        {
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

        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private void SetCookies(string cookieName, string cookieValue)
        {
            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(15),
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            };
            Response.Cookies.Append(cookieName, cookieValue, options);
        }
    }
}