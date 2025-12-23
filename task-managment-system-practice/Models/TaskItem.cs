using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace task_managment_system_practice.Models
{
    public enum TaskStatus
    {
        Pending,
        Completed
    }

    public class TaskItem
    {
        [Key]
        public int TaskId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 200 characters")]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Please select a user to assign")]
        [Display(Name = "Assigned To")]
        public int AssignedToId { get; set; }

        [Display(Name = "Assigned By")]
        public int AssignedById { get; set; }

        [Required(ErrorMessage = "Deadline is required")]
        [Display(Name = "Deadline")]
        [DataType(DataType.DateTime)]
        public DateTime Deadline { get; set; }

        [Required]
        [Display(Name = "Status")]
        public TaskStatus Status { get; set; } = TaskStatus.Pending;

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Updated At")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("AssignedToId")]
        public virtual User? AssignedTo { get; set; }

        [ForeignKey("AssignedById")]
        public virtual User? AssignedBy { get; set; }
    }
}
