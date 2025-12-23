namespace task_managment_system_practice.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalTasks { get; set; }
        public int PendingTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int TotalUsers { get; set; }
        public List<TaskItem> RecentTasks { get; set; } = new List<TaskItem>();
    }
}
