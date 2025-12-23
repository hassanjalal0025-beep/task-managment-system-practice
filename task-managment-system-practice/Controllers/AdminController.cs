using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using task_managment_system_practice.Data;
using task_managment_system_practice.Models;
using task_managment_system_practice.Models.ViewModels;

namespace task_managment_system_practice.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var viewModel = new DashboardViewModel
            {
                TotalTasks = await _context.Tasks.CountAsync(),
                PendingTasks = await _context.Tasks.CountAsync(t => t.Status == Models.TaskStatus.Pending),
                CompletedTasks = await _context.Tasks.CountAsync(t => t.Status == Models.TaskStatus.Completed),
                TotalUsers = await _context.Users.CountAsync(u => u.Role == UserRole.User),
                RecentTasks = await _context.Tasks
                    .Include(t => t.AssignedTo)
                    .Include(t => t.AssignedBy)
                    .OrderByDescending(t => t.CreatedAt)
                    .Take(10)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        #region Task Management

        public async Task<IActionResult> Tasks(string? status)
        {
            var tasksQuery = _context.Tasks
                .Include(t => t.AssignedTo)
                .Include(t => t.AssignedBy)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<Models.TaskStatus>(status, out var taskStatus))
            {
                tasksQuery = tasksQuery.Where(t => t.Status == taskStatus);
            }

            var tasks = await tasksQuery.OrderByDescending(t => t.CreatedAt).ToListAsync();
            ViewBag.StatusFilter = status;
            return View(tasks);
        }

        public async Task<IActionResult> TaskDetails(int id)
        {
            var task = await _context.Tasks
                .Include(t => t.AssignedTo)
                .Include(t => t.AssignedBy)
                .FirstOrDefaultAsync(t => t.TaskId == id);

            if (task == null)
            {
                return NotFound();
            }

            return View(task);
        }

        public async Task<IActionResult> CreateTask()
        {
            await PopulateUsersDropdown();
            return View(new TaskCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTask(TaskCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateUsersDropdown();
                return View(model);
            }

            var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var task = new TaskItem
            {
                Title = model.Title,
                Description = model.Description,
                AssignedToId = model.AssignedToId,
                AssignedById = adminId,
                Deadline = model.Deadline,
                Status = Models.TaskStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Task created successfully!";
            return RedirectToAction(nameof(Tasks));
        }

        public async Task<IActionResult> EditTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            var viewModel = new TaskEditViewModel
            {
                TaskId = task.TaskId,
                Title = task.Title,
                Description = task.Description,
                AssignedToId = task.AssignedToId,
                Deadline = task.Deadline,
                Status = task.Status
            };

            await PopulateUsersDropdown(task.AssignedToId);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTask(TaskEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateUsersDropdown(model.AssignedToId);
                return View(model);
            }

            var task = await _context.Tasks.FindAsync(model.TaskId);
            if (task == null)
            {
                return NotFound();
            }

            task.Title = model.Title;
            task.Description = model.Description;
            task.AssignedToId = model.AssignedToId;
            task.Deadline = model.Deadline;
            task.Status = model.Status;
            task.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Task updated successfully!";
            return RedirectToAction(nameof(Tasks));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Task deleted successfully!";
            return RedirectToAction(nameof(Tasks));
        }

        #endregion

        #region User Management

        public async Task<IActionResult> Users()
        {
            var users = await _context.Users
                .Include(u => u.AssignedTasks)
                .OrderBy(u => u.Username)
                .ToListAsync();

            return View(users);
        }

        public async Task<IActionResult> UserDetails(int id)
        {
            var user = await _context.Users
                .Include(u => u.AssignedTasks)
                    .ThenInclude(t => t.AssignedBy)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        public async Task<IActionResult> UserTasks(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var tasks = await _context.Tasks
                .Include(t => t.AssignedBy)
                .Where(t => t.AssignedToId == id)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            ViewBag.User = user;
            return View(tasks);
        }

        #endregion

        private async Task PopulateUsersDropdown(int? selectedUserId = null)
        {
            var users = await _context.Users
                .Where(u => u.Role == UserRole.User)
                .OrderBy(u => u.Username)
                .ToListAsync();

            ViewBag.Users = new SelectList(users, "UserId", "Username", selectedUserId);
        }
    }
}
