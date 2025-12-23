using Microsoft.EntityFrameworkCore;
using task_managment_system_practice.Models;

namespace task_managment_system_practice.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Configure TaskItem entity
            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.HasKey(e => e.TaskId);

                // Relationship: Task -> AssignedTo (User)
                entity.HasOne(t => t.AssignedTo)
                    .WithMany(u => u.AssignedTasks)
                    .HasForeignKey(t => t.AssignedToId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Relationship: Task -> AssignedBy (Admin/User)
                entity.HasOne(t => t.AssignedBy)
                    .WithMany(u => u.CreatedTasks)
                    .HasForeignKey(t => t.AssignedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
