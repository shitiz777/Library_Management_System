using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using LMS.Data;
using LMS.Models;

namespace LMS.Controllers
{
    public class DashboardController : Controller
    {
        private readonly LibraryContext _context;
        private readonly IConfiguration _config;

        public DashboardController(LibraryContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardModel();

            model.TotalBooks = await _context.Books13.CountAsync();
            model.TotalPublications = await _context.Publications.CountAsync();
            model.TotalBorrowings = await _context.BorrowRecords13.CountAsync();

            var connStr = _config.GetConnectionString("DefaultConnection");
            try
            {
                using var conn = new SqlConnection(connStr);
                await conn.OpenAsync();

                using var cmd1 = new SqlCommand("SELECT COUNT(*) FROM Students", conn);
                var s = await cmd1.ExecuteScalarAsync();
                model.TotalStudents = s != null ? Convert.ToInt32(s) : 0;

                using var cmd2 = new SqlCommand("SELECT COUNT(*) FROM Librarians", conn);
                var l = await cmd2.ExecuteScalarAsync();
                model.TotalLibrarians = l != null ? Convert.ToInt32(l) : 0;
            }
            catch
            {
                // tables might not exist
                model.TotalStudents = 0;
                model.TotalLibrarians = 0;
            }

            return View(model);
        }
    }
}
