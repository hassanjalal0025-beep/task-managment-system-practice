using task_managment_system_practice.Models;

namespace task_managment_system_practice.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Check if already seeded
            if (context.Users.Any())
            {
                return;
            }

            // Create Admin user
            var admin = new User
            {
                Username = "admin",
                Email = "admin@taskmanager.com",
                Password = "Admin123",
                Role = UserRole.Admin,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Create sample Users
            var user1 = new User
            {
                Username = "john_doe",
                Email = "john@example.com",
                Password = "User123",
                Role = UserRole.User,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var user2 = new User
            {
                Username = "jane_smith",
                Email = "jane@example.com",
                Password = "User123",
                Role = UserRole.User,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var user3 = new User
            {
                Username = "bob_wilson",
                Email = "bob@example.com",
                Password = "User123",
                Role = UserRole.User,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            context.Users.AddRange(admin, user1, user2, user3);
            await context.SaveChangesAsync();

            // Create sample Tasks
            var tasks = new List<TaskItem>
            {
                new TaskItem
                {
                    Title = "Complete Project Documentation",
                    Description = "Write comprehensive documentation for the new project module including API specifications and user guides.",
                    AssignedToId = user1.UserId,
                    AssignedById = admin.UserId,
                    Deadline = DateTime.UtcNow.AddDays(7),
                    Status = Models.TaskStatus.Pending,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new TaskItem
                {
                    Title = "Fix Login Bug",
                    Description = "Investigate and fix the login timeout issue reported by users.",
                    AssignedToId = user1.UserId,
                    AssignedById = admin.UserId,
                    Deadline = DateTime.UtcNow.AddDays(2),
                    Status = Models.TaskStatus.Completed,
                    CreatedAt = DateTime.UtcNow.AddDays(-3),
                    UpdatedAt = DateTime.UtcNow
                },
                new TaskItem
                {
                    Title = "Design New Dashboard",
                    Description = "Create wireframes and mockups for the new admin dashboard.",
                    AssignedToId = user2.UserId,
                    AssignedById = admin.UserId,
                    Deadline = DateTime.UtcNow.AddDays(14),
                    Status = Models.TaskStatus.Pending,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new TaskItem
                {
                    Title = "Database Optimization",
                    Description = "Optimize database queries and add appropriate indexes for better performance.",
                    AssignedToId = user3.UserId,
                    AssignedById = admin.UserId,
                    Deadline = DateTime.UtcNow.AddDays(5),
                    Status = Models.TaskStatus.Pending,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new TaskItem
                {
                    Title = "Code Review",
                    Description = "Review pull requests from the development team.",
                    AssignedToId = user2.UserId,
                    AssignedById = admin.UserId,
                    Deadline = DateTime.UtcNow.AddDays(1),
                    Status = Models.TaskStatus.Completed,
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    UpdatedAt = DateTime.UtcNow
                }
            };

            context.Tasks.AddRange(tasks);
            await context.SaveChangesAsync();
        }
    }
}
