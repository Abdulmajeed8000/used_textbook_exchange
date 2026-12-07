using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsedTextbookExchange.Models;

namespace UsedTextbookExchange.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Signup()
        {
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

        public IActionResult Login()
        {
            ViewBag.RememberedEmail = Request.Cookies["RememberEmail"];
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
                return View();
            }

            SetSession(seller);

            if (rememberMe != null)
            {
                CookieOptions options = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(15),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict
                };
                Response.Cookies.Append("RememberEmail", seller.Email, options);
            }
            else
            {
                Response.Cookies.Delete("RememberEmail");
            }

            return RedirectToAction("Index", "Books");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("SellerEmail") == null)
            {
                return RedirectToAction("Login");
            }

            ViewBag.sessionName = HttpContext.Session.GetString("SellerName");
            ViewBag.sessionEmail = HttpContext.Session.GetString("SellerEmail");
            return View();
        }

        private void SetSession(Seller seller)
        {
            HttpContext.Session.SetString("SellerEmail", seller.Email);
            HttpContext.Session.SetString("SellerName", seller.FullName);
        }
    }
}