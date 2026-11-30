namespace ServerManagement.Models
{
    public enum ETaskState
    {
        InProgress,
        Open,
        Done
    }

    public class TaskItem
    {
        public string? name { get; set; }
        public ETaskState state { get; set; }
        public DateTime? completedAt { get; set; }

    }
}
