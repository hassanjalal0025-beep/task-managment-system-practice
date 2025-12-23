using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using task_managment_system_practice.Data;
using task_managment_system_practice.Models;
using task_managment_system_practice.Models.ViewModels;

namespace task_managment_system_practice.Controllers
{
    [Authorize(Roles = "User")]
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        }

        public async Task<IActionResult> Dashboard(string? status)
        {
            var userId = GetCurrentUserId();

            var tasksQuery = _context.Tasks
                .Include(t => t.AssignedBy)
                .Where(t => t.AssignedToId == userId);

            var allTasks = await tasksQuery.ToListAsync();

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<Models.TaskStatus>(status, out var taskStatus))
            {
                tasksQuery = tasksQuery.Where(t => t.Status == taskStatus);
            }

            var viewModel = new UserDashboardViewModel
            {
                TotalTasks = allTasks.Count,
                PendingTasks = allTasks.Count(t => t.Status == Models.TaskStatus.Pending),
                CompletedTasks = allTasks.Count(t => t.Status == Models.TaskStatus.Completed),
                Tasks = await tasksQuery.OrderByDescending(t => t.CreatedAt).ToListAsync(),
                StatusFilter = status
            };

            return View(viewModel);
        }

        public async Task<IActionResult> TaskDetails(int id)
        {
            var userId = GetCurrentUserId();

            var task = await _context.Tasks
                .Include(t => t.AssignedBy)
                .FirstOrDefaultAsync(t => t.TaskId == id && t.AssignedToId == userId);

            if (task == null)
            {
                return NotFound();
            }

            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, Models.TaskStatus status)
        {
            var userId = GetCurrentUserId();

            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.TaskId == id && t.AssignedToId == userId);

            if (task == null)
            {
                return NotFound();
            }

            task.Status = status;
            task.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] = status == Models.TaskStatus.Completed 
                ? "Task marked as completed!" 
                : "Task status updated!";

            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsCompleted(int id)
        {
            return await UpdateStatus(id, Models.TaskStatus.Completed);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsPending(int id)
        {
            return await UpdateStatus(id, Models.TaskStatus.Pending);
        }

        public async Task<IActionResult> Profile()
        {
            var userId = GetCurrentUserId();
            var user = await _context.Users
                .Include(u => u.AssignedTasks)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }
    }
}
