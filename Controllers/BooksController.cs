using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LMS.Data;
using LMS.Models;
using LMS.Models.ViewModels;

namespace LMS.Controllers
{
    public class BooksController : Controller
    {
        private readonly LibraryContext _context;
        private const int PageSize = 5;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchQuery, int page = 1)
        {
            var baseQuery = _context.Books13
                .Include(b => b.BorrowRecords)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                var q = searchQuery.Trim().ToLower();
                baseQuery = baseQuery.Where(b =>
                    (b.Title ?? "").ToLower().Contains(q) ||
                    (b.Author ?? "").ToLower().Contains(q) ||
                    (b.ISBN ?? "").ToLower().Contains(q));
            }

            var total = await baseQuery.CountAsync();
            var totalPages = (int)Math.Ceiling(total / (double)PageSize);
            if (totalPages == 0) totalPages = 1;
            if (page < 1) page = 1;
            if (page > totalPages) page = totalPages;

            var books = await baseQuery
                .OrderBy(b => b.Title)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            var vm = new BookListViewModel
            {
                Books = books,
                SearchQuery = searchQuery,
                CurrentPage = page,
                TotalPages = totalPages
            };

            return View(vm);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books13
                .Include(b => b.BorrowRecords)
                .FirstOrDefaultAsync(b => b.BookId == id);

            if (book == null) return NotFound();

            return View(book);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (!ModelState.IsValid) return View(book);
            try
            {
                _context.Books13.Add(book);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Book created successfully";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["ErrorMessage"] = "Error creating book";
                return View(book);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var book = await _context.Books13.FindAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.BookId) return NotFound();
            if (!ModelState.IsValid) return View(book);

            try
            {
                _context.Books13.Update(book);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Book updated";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["ErrorMessage"] = "Error updating book";
                return View(book);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var book = await _context.Books13.FindAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books13.FindAsync(id);
            if (book == null) return NotFound();

            try
            {
                _context.Books13.Remove(book);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Book deleted";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["ErrorMessage"] = "Error deleting book";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
