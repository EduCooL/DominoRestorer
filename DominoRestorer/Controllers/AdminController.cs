using DominoRestorer.Data;
using DominoRestorer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;
    public AdminController(AppDbContext db) => _db = db;

    // Список всех задач
    public async Task<IActionResult> Index()
    {
        var tasks = await _db.TestTasks.OrderByDescending(t => t.CreatedAt).ToListAsync();
        return View(tasks);
    }

    [HttpGet]
    public IActionResult CreateTask()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask(TestTask task)
    {
        task.CreatedAt = DateTime.UtcNow;
        _db.TestTasks.Add(task);
        await _db.SaveChangesAsync();
        return RedirectToAction("ManageTests", new { id = task.Id });
    }

    [HttpPost]
    public async Task<IActionResult> EditTask(TestTask task)
    {
        if (ModelState.IsValid)
        {
            _db.Update(task);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(task);
    }

    // Удаление задачей
    [HttpPost]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var task = await _db.TestTasks.FindAsync(id);
        if (task != null)
        {
            _db.TestTasks.Remove(task);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    // Просмотр и добавление тестов для конкретной задачи
    public async Task<IActionResult> ManageTests(int id)
    {
        var task = await _db.TestTasks
            .Include(t => t.TestCases)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null) return NotFound();
        return View(task);
    }
    [HttpPost]
    public async Task<IActionResult> AddTestCase(int testTaskId, string inputData, string outputData)
    {
        var testCase = new TestCase
        {
            TestTaskId = testTaskId,
            InputData = inputData ?? "",
            OutputData = outputData ?? ""
        };

        _db.TestCases.Add(testCase);
        await _db.SaveChangesAsync();

        return RedirectToAction("ManageTests", new { id = testTaskId });
    }
    // Удаление конкретного теста
    [HttpPost]
    public async Task<IActionResult> DeleteTestCase(int id, int taskId)
    {
        var test = await _db.TestCases.FindAsync(id);
        if (test != null)
        {
            _db.TestCases.Remove(test);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(ManageTests), new { id = taskId });
    }

    // Список всех зарегистрированных пользователей
    public async Task<IActionResult> Users()
    {
        var users = await _db.Users
            .OrderBy(u => u.Email)
            .ToListAsync();
        return View(users);
    }

    // Просмотр истории конкретного пользователя
    public async Task<IActionResult> UserHistory(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound();

        var history = await _db.TestHistories
            .Include(h => h.TestTask)
            .Where(h => h.UserId == userId)
            .OrderByDescending(h => h.ExecutionDate)
            .ToListAsync();

        ViewBag.UserName = user.Email;
        return View(history);
    }
}