namespace task_managment_system_practice.Models.ViewModels
{
    public class UserDashboardViewModel
    {
        public int TotalTasks { get; set; }
        public int PendingTasks { get; set; }
        public int CompletedTasks { get; set; }
        public List<TaskItem> Tasks { get; set; } = new List<TaskItem>();
        public string? StatusFilter { get; set; }
    }
}
