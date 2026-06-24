using System.Collections.Generic;
using TaskManager.Core.Models;

namespace TaskManager.Core.Services
{
    public interface ITaskRepository
    {
        IEnumerable<TaskItem> GetAllTasks();
        TaskItem GetTaskById(int id);
        void AddTask(TaskItem task);
        void UpdateTask(TaskItem task);
        void DeleteTask(int id);
        IEnumerable<TaskItem> GetTasksByStatus(TaskState status);
        IEnumerable<TaskItem> SearchTasks(string searchTerm);
        IEnumerable<TaskItem> GetImportantTasks();
        void SaveToFile(string filePath);
        void LoadFromFile(string filePath);
        int GetCompletedTasksCount();
        int GetOverdueTasksCount();
    }
}