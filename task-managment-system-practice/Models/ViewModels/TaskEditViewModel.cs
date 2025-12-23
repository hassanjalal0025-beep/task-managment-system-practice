using System.ComponentModel.DataAnnotations;

namespace task_managment_system_practice.Models.ViewModels
{
    public class TaskEditViewModel
    {
        public int TaskId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 200 characters")]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Please select a user to assign")]
        [Display(Name = "Assign To")]
        public int AssignedToId { get; set; }

        [Required(ErrorMessage = "Deadline is required")]
        [Display(Name = "Deadline")]
        [DataType(DataType.DateTime)]
        public DateTime Deadline { get; set; }

        [Required]
        [Display(Name = "Status")]
        public TaskStatus Status { get; set; }
    }
}
