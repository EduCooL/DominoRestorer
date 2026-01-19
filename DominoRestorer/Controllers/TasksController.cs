using DominoRestorer.Data;
using DominoRestorer.Models;
using DominoRestorer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DominoRestorer.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly AppDbContext _db;
        public TasksController(AppDbContext db) => _db = db;

        // Список задач
        public async Task<IActionResult> Index()
        {
            var tasks = await _db.TestTasks.ToListAsync();
            return View(tasks);
        }

        // Детали задачи и форма ответа
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Загружаем задачу и историю решений этого пользователя для этой задачи
            var task = await _db.TestTasks
                .Include(t => t.TestCases)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null) return NotFound();

            // Получаем историю именно для этой задачи и этого юзера
            var history = await _db.TestHistories
                .Where(h => h.TestTaskId == id && h.UserId == userId)
                .OrderByDescending(h => h.ExecutionDate)
                .ToListAsync();

            // Передаем историю через ViewBag
            ViewBag.History = history;

            return View(task);
        }

        // Обработка решения
        [HttpPost]
        public async Task<IActionResult> SubmitResult(int taskId, string answer, [FromServices] PythonRunner python)
        {
            var task = await _db.TestTasks
                .Include(t => t.TestCases)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null) return NotFound();

            bool allPassed = true;
            string detailedNotes = "";
            int testCount = 1;

            foreach (var test in task.TestCases)
            {
                var (userOutput, error) = await python.ExecuteCodeAsync(answer, test.InputData);

                // Добавляем явные границы блока теста
                detailedNotes += $"=== Тест №{testCount} ===\n";

                if (!string.IsNullOrEmpty(error))
                {
                    detailedNotes += $"❌ КРИТИЧЕСКАЯ ОШИБКА:\n{error}\n";
                    allPassed = false;
                    break;
                }

                bool currentPassed = userOutput.Trim() == test.OutputData.Trim();

                if (currentPassed)
                {
                    detailedNotes += $"✅ СТАТУС: ПРОЙДЕН\n";
                    detailedNotes += $"ВХОД: {test.InputData.Replace("\n", " ")}\n";
                    detailedNotes += $"ВЫХОД: {userOutput.Trim()}\n";
                }
                else
                {
                    detailedNotes += $"❌ СТАТУС: ПРОВАЛЕН\n";
                    detailedNotes += $"ВХОД: {test.InputData.Replace("\n", " ")}\n";
                    detailedNotes += $"ОЖИДАЛОСЬ: {test.OutputData.Trim()}\n";
                    detailedNotes += $"ПОЛУЧЕНО: {userOutput.Trim()}\n";
                    allPassed = false;
                    break;
                }
                detailedNotes += "==================\n\n";
                testCount++;
            }

            if (allPassed) detailedNotes = "Все тесты пройдены успешно\n\n" + detailedNotes;

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var historyEntry = new TestHistory
            {
                UserId = userId,
                TestTaskId = taskId,
                SubmittedAnswer = answer,
                IsPassed = allPassed,
                Notes = detailedNotes,
                ExecutionDate = DateTime.UtcNow
            };

            _db.TestHistories.Add(historyEntry);
            await _db.SaveChangesAsync();

            return RedirectToAction("Details", new { id = taskId });
        }

    }
}
