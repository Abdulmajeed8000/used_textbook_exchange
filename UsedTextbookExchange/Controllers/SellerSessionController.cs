using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsedTextbookExchange.Models;

namespace UsedTextbookExchange.Controllers
{
    // parent class for logging in and cookies
    public abstract class SellerSessionController : Controller
    {
        protected readonly ApplicationDbContext _context;

        public SellerSessionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // if the session has ended but a cookie exists
        // the seller is logged back in automatically
        protected async Task<string?> GetLoggedInEmail()
        {
            string? email = HttpContext.Session.GetString("SellerEmail");
            if (email != null)
            {
                return email;
            }

            string? token = Request.Cookies["RememberToken"];
            if (token == null)
            {
                return null;
            }

            var seller = await _context.Seller.FirstOrDefaultAsync(s => s.RememberToken == token);
            if (seller == null)
            {
                return null;   // old or fake
            }

            SetSession(seller);
            return seller.Email;
        }

        protected void SetSession(Seller seller)
        {
            HttpContext.Session.SetString("SellerEmail", seller.Email);
            HttpContext.Session.SetString("SellerName", seller.FullName);
            SetCookies("userName", seller.FullName);
        }

        protected void SetCookies(string cookieName, string cookieValue)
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