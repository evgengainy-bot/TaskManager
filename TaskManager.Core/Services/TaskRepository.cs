using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Xml.Serialization;
using TaskManager.Core.Models;

namespace TaskManager.Core.Services
{
    public class TaskRepository : ITaskRepository
    {
        private List<TaskItem> _tasks = new List<TaskItem>();
        private int _nextId = 1;

        public IEnumerable<TaskItem> GetAllTasks()
        {
            return _tasks.OrderBy(t => t.DueDate);
        }

        public TaskItem GetTaskById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        public void AddTask(TaskItem task) 
        {
            task.Id = _nextId++;
            _tasks.Add(task);
        }

        public void UpdateTask(TaskItem task)
        {
            var existing = GetTaskById(task.Id);
            if (existing != null)
            {
                existing.Title = task.Title;
                existing.Description = task.Description;
                existing.Priority = task.Priority;
                existing.DueDate = task.DueDate;
                existing.Status = task.Status;
                existing.IsImportant = task.IsImportant;

                if (task.Status == TaskState.Завершена)
                {
                    existing.CompletedAt = DateTime.Now;
                }
            }
        }

        public void DeleteTask(int id)
        {
            var task = GetTaskById(id);
            if (task != null)
            {
                _tasks.Remove(task);
            }
        }

        public IEnumerable<TaskItem> GetTasksByStatus(TaskState status)
        {
            return _tasks.Where(t => t.Status == status);
        }

        public IEnumerable<TaskItem> SearchTasks(string searchTerm) 
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return _tasks;

            return _tasks.Where(t =>
                t != null &&
                (
                    (!string.IsNullOrEmpty(t.Title) && t.Title.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(t.Description) && t.Description.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0)
                )
            );
        }

        public IEnumerable<TaskItem> GetImportantTasks()
        {
            return _tasks.Where(t => t.IsImportant);
        }

        public void SaveToFile(string filePath)
        {
            var serializer = new XmlSerializer(typeof(List<TaskItem>));
            using (var writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, _tasks);
            }
        }

        public void LoadFromFile(string filePath) 
        {
            if (!File.Exists(filePath)) 
                return;

            var serializer = new XmlSerializer(typeof(List<TaskItem>));
            using (var reader = new StreamReader(filePath))
            {
                var tasks = (List<TaskItem>)serializer.Deserialize(reader);
                if (tasks != null)
                {
                    _tasks = tasks;
                    _nextId = _tasks.Any() ? _tasks.Max(t => t.Id) + 1 : 1;
                }
            }
        }

        public int GetCompletedTasksCount()
        {
            return _tasks.Count(t => t.Status == TaskState.Завершена);
        }

        public int GetOverdueTasksCount()
        {
            return _tasks.Count(t => t.IsOverdue());
        }
    }
}