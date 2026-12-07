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

        // GET: /  or  /Home/Index?searchBook=CPIS
        // Shows all books from the database, or only the ones matching the search.
        public async Task<IActionResult> Index(string? searchBook)
        {
            // Cookies (slides 177-179): the visitor's name (or "guest") and their browser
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

            // Search (slides 140-146): filter by book title or course code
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

        // GET: /Home/About
        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // Creates a cookie in the visitor's browser (slide 177)
        private void SetCookies(string cookieName, string cookieValue)
        {
            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(15),   // cookie expires in 15 days
                HttpOnly = true,                      // JavaScript cannot read it
                Secure = true,                        // only sent over HTTPS
                SameSite = SameSiteMode.Strict        // only sent from our own site
            };
            Response.Cookies.Append(cookieName, cookieValue, options);
        }
    }
}