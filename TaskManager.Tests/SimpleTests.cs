using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TaskManager.Core.Models;
using TaskManager.Core.Services;

namespace TaskManager.Tests
{
    [TestClass]
    public class SimpleTests
    {
        [TestMethod]
        public void Task_CanBeCreated()
        {
            var task = new TaskItem();
            task.Title = "Моя задача";
            Assert.AreEqual("Моя задача", task.Title);
        }

        [TestMethod]
        public void Repository_CanAddTask()
        {
            var repo = new TaskRepository();
            var task = new TaskItem();
            task.Title = "Тест";
            repo.AddTask(task);
            var all = repo.GetAllTasks();
            Assert.AreEqual(1, all.Count());
        }

        [TestMethod]
        public void Repository_CanDeleteTask()
        {
            var repo = new TaskRepository();
            var task = new TaskItem();
            task.Title = "Для удаления";
            repo.AddTask(task);
            int id = task.Id;
            repo.DeleteTask(id);
            var all = repo.GetAllTasks();
            Assert.AreEqual(0, all.Count());
        }

        [TestMethod]
        public void Repository_CanSearch()
        {
            var repo = new TaskRepository();
            var task1 = new TaskItem();
            task1.Title = "Купить хлеб";
            repo.AddTask(task1);
            var task2 = new TaskItem();
            task2.Title = "Сделать уроки";
            repo.AddTask(task2);

            var result = repo.SearchTasks("хлеб");
            Assert.AreEqual(1, result.Count());
        }

        [TestMethod]
        public void Task_CanBeImportant()
        {
            var task = new TaskItem();
            task.IsImportant = true;
            Assert.IsTrue(task.IsImportant);
        }

        [TestMethod]
        public void Task_CanChangeStatus()
        {
            var task = new TaskItem();
            task.Status = TaskState.Новая;
            task.Status = TaskState.ВПроцессе;
            Assert.AreEqual(TaskState.ВПроцессе, task.Status);
        }

        [TestMethod]
        public void Task_IsOverdue_WhenDatePassed()
        {
            var task = new TaskItem();
            task.DueDate = DateTime.Now.AddDays(-1);
            task.Status = TaskState.Новая;
            Assert.IsTrue(task.IsOverdue());
        }

        [TestMethod]
        public void Task_IsNotOverdue_WhenFuture()
        {
            var task = new TaskItem();
            task.DueDate = DateTime.Now.AddDays(1);
            task.Status = TaskState.Новая;
            Assert.IsFalse(task.IsOverdue());
        }

        [TestMethod]
        public void Repository_CanUpdateTask()
        {
            var repo = new TaskRepository();
            var task = new TaskItem();
            task.Title = "Старое название";
            repo.AddTask(task);

            task.Title = "Новое название";
            repo.UpdateTask(task);

            var updated = repo.GetTaskById(task.Id);
            Assert.AreEqual("Новое название", updated.Title);
        }
    }
}