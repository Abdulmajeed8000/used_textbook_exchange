using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsedTextbookExchange.Models;

namespace UsedTextbookExchange.Controllers
{

    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            string? email = HttpContext.Session.GetString("SellerEmail");
            if (email == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var myBooks = await _context.Book.Where(b => b.SellerEmail == email).ToListAsync();
            return View(myBooks);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book.FirstOrDefaultAsync(m => m.Id == id);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("SellerEmail") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Author,CourseCode,Condition,Price,SellerPhone,Notes")] Book book)
        {
            string? email = HttpContext.Session.GetString("SellerEmail");
            if (email == null)
            {
                return RedirectToAction("Login", "Account");
            }

            book.SellerEmail = email;

            if (book.Price < 0 || book.Price > 1000)
            {
                ViewBag.Error = "السعر يجب أن يكون بين 0 و 1000.";
                return View(book);
            }

            if (ModelState.IsValid)
            {
                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Error = "يرجى تعبئة جميع الحقول المطلوبة.";
            return View(book);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            string? email = HttpContext.Session.GetString("SellerEmail");
            if (email == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            if (book.SellerEmail != email)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Author,CourseCode,Condition,Price,SellerPhone,Notes")] Book book)
        {
            string? email = HttpContext.Session.GetString("SellerEmail");
            if (email == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (id != book.Id)
            {
                return NotFound();
            }

            var existing = await _context.Book.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            if (existing.SellerEmail != email)
            {
                return RedirectToAction(nameof(Index));
            }

            if (book.Price < 0 || book.Price > 1000)
            {
                ViewBag.Error = "السعر يجب أن يكون بين 0 و 1000.";
                return View(book);
            }

            if (ModelState.IsValid)
            {
                existing.Title = book.Title;
                existing.Author = book.Author;
                existing.CourseCode = book.CourseCode;
                existing.Condition = book.Condition;
                existing.Price = book.Price;
                existing.SellerPhone = book.SellerPhone;
                existing.Notes = book.Notes;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Error = "يرجى تعبئة جميع الحقول المطلوبة.";
            return View(book);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            string? email = HttpContext.Session.GetString("SellerEmail");
            if (email == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book.FirstOrDefaultAsync(m => m.Id == id);
            if (book == null)
            {
                return NotFound();
            }

            if (book.SellerEmail != email)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            string? email = HttpContext.Session.GetString("SellerEmail");
            if (email == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var book = await _context.Book.FindAsync(id);
            if (book != null && book.SellerEmail == email)
            {
                _context.Book.Remove(book);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}