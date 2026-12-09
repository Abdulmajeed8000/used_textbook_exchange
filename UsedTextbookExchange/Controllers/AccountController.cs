using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsedTextbookExchange.Models;

namespace UsedTextbookExchange.Controllers
{
    public class AccountController : SellerSessionController
    {
        public AccountController(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IActionResult> Signup()
        {
            await GetLoggedInEmail();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Signup([Bind("FullName,Email,Password,Major,Year,Phone")] Seller seller, string confirmPassword)
        {
            if (seller.Password != confirmPassword)
            {
                ViewBag.Error = "كلمتا المرور غير متطابقتين.";
                return View(seller);
            }

            var existing = await _context.Seller.FirstOrDefaultAsync(s => s.Email == seller.Email);
            if (existing != null)
            {
                ViewBag.Error = "هذا البريد مسجل مسبقاً، سجّل دخولك بدلاً من ذلك.";
                return View(seller);
            }

            if (ModelState.IsValid)
            {
                _context.Add(seller);
                await _context.SaveChangesAsync();

                SetSession(seller);
                return RedirectToAction("Index", "Books");
            }

            ViewBag.Error = "يرجى تعبئة جميع الحقول المطلوبة.";
            return View(seller);
        }

        public async Task<IActionResult> Login()
        {
            if (await GetLoggedInEmail() != null)
            {
                return RedirectToAction("Index", "Books");
            }

            ViewBag.RememberedEmail = Request.Cookies["RememberEmail"];
            ViewBag.RememberChecked = Request.Cookies["RememberEmail"];
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string userEmail, string userPassword, string? rememberMe)
        {
            var seller = await _context.Seller
                .FirstOrDefaultAsync(s => s.Email == userEmail && s.Password == userPassword);

            if (seller == null)
            {
                ViewBag.Error = "البريد الإلكتروني أو كلمة المرور غير صحيحة.";
                ViewBag.RememberedEmail = userEmail;
                ViewBag.RememberChecked = rememberMe;
                return View();
            }

            SetSession(seller);

            if (rememberMe != null)
            {
                SetCookies("RememberEmail", seller.Email);

                string token = Guid.NewGuid().ToString();
                seller.RememberToken = token;
                await _context.SaveChangesAsync();
                SetCookies("RememberToken", token);
            }
            else
            {
                Response.Cookies.Delete("RememberEmail");
                Response.Cookies.Delete("RememberToken");
            }

            return RedirectToAction("Index", "Books");
        }

        public async Task<IActionResult> Logout()
        {
            string? email = await GetLoggedInEmail();
            if (email != null)
            {
                var seller = await _context.Seller.FirstOrDefaultAsync(s => s.Email == email);
                if (seller != null)
                {
                    seller.RememberToken = null;
                    await _context.SaveChangesAsync();
                }
            }

            HttpContext.Session.Clear();
            Response.Cookies.Delete("RememberToken");
            SetCookies("userName", "guest");
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Index()
        {
            if (await GetLoggedInEmail() == null)
            {
                return RedirectToAction("Login");
            }

            ViewBag.sessionName = HttpContext.Session.GetString("SellerName");
            ViewBag.sessionEmail = HttpContext.Session.GetString("SellerEmail");
            return View();
        }
    }
}