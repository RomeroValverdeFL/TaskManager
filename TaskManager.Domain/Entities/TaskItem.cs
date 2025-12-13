using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities
{
    public class TaskItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public string AssignedUser { get; set; } = string.Empty;
        public EnumTaskStatus Status { get; set; } = EnumTaskStatus.Pending;
    }
}
