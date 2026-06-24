using System;
using System.Linq;
using System.Windows;
using TaskManager.Core.Models;
using TaskManager.Core.Services;

namespace TaskManager.WPF
{
    public partial class MainWindow : Window
    {
        private TaskRepository _repository = new TaskRepository();

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += (s, e) => RefreshTasks();
        }

        private void RefreshTasks()
        {
            try
            {
                if (cmbFilter == null || txtSearch == null || lvTasks == null)
                    return;

                var selectedItem = cmbFilter.SelectedItem as System.Windows.Controls.ComboBoxItem;
                var filter = selectedItem?.Content?.ToString() ?? "Все задачи";
                var searchText = txtSearch?.Text ?? "";

                var tasks = _repository.GetAllTasks();

                if (filter != "Все задачи" && !string.IsNullOrEmpty(filter))
                {
                    if (Enum.TryParse<TaskState>(filter, out var status))
                    {
                        tasks = tasks.Where(t => t.Status == status);
                    }
                }

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    tasks = tasks.Where(t =>
                        t.Title.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        t.Description.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0);
                }

                lvTasks.ItemsSource = tasks.ToList();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                var allTasks = _repository.GetAllTasks();
                if (lblTotal != null) lblTotal.Text = allTasks.Count().ToString();
                if (lblCompleted != null) lblCompleted.Text = _repository.GetCompletedTasksCount().ToString();
                if (lblOverdue != null) lblOverdue.Text = _repository.GetOverdueTasksCount().ToString();
            }
            catch { }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddEditTaskWindow();
            if (dialog.ShowDialog() == true)
            {
                _repository.AddTask(dialog.TaskItem);
                RefreshTasks();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (lvTasks.SelectedItem is TaskItem selected)
            {
                var dialog = new AddEditTaskWindow(selected);
                if (dialog.ShowDialog() == true)
                {
                    _repository.UpdateTask(dialog.TaskItem);
                    RefreshTasks();
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу для редактирования", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (lvTasks.SelectedItem is TaskItem selected)
            {
                if (MessageBox.Show($"Удалить задачу \"{selected.Title}\"?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _repository.DeleteTask(selected.Id);
                    RefreshTasks();
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу для удаления", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void cmbFilter_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            RefreshTasks();
        }

        private void txtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            RefreshTasks();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog();
            dialog.Filter = "XML файлы (*.xml)|*.xml";
            dialog.DefaultExt = "xml";

            if (dialog.ShowDialog() == true)
            {
                _repository.SaveToFile(dialog.FileName);
                MessageBox.Show("Задачи сохранены успешно!", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "XML файлы (*.xml)|*.xml";
            dialog.DefaultExt = "xml";

            if (dialog.ShowDialog() == true)
            {
                _repository.LoadFromFile(dialog.FileName);
                RefreshTasks();
                MessageBox.Show("Задачи загружены успешно!", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}