using System;

namespace TaskManager.Core.Models
{
    public enum TaskPriority
    {
        Низкий,
        Средний,
        Высокий
    }
    
    public enum TaskState
    {
        Новая,
        ВПроцессе,
        Завершена
    }

    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public TaskPriority Priority { get; set; }
        public DateTime DueDate { get; set; }
        public TaskState Status { get; set; }
        public bool IsImportant { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime CompletedAt { get; set; }

        public TaskItem()
        {
            CreatedAt = DateTime.Now;
            Status = TaskState.Новая;
        }

        public bool IsOverdue()
        {
            return Status != TaskState.Завершена && DueDate < DateTime.Now;
        }
    }
}