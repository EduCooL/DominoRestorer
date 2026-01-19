using DominoRestorer.Data;
using DominoRestorer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace DominoRestorer.Controllers
{
    [Authorize]
    public class HistoryController : Controller
    {
        private readonly AppDbContext _db;
        public HistoryController(AppDbContext db) => _db = db;

        public async Task<IActionResult> MyResults()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var history = await _db.TestHistories
                .Include(h => h.TestTask)
                .Where(h => h.UserId == userId)
                .OrderByDescending(h => h.ExecutionDate)
                .ToListAsync();

            return View(history);
        }
    }
}
