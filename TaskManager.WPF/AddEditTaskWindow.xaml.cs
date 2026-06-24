using System;
using System.Windows;
using TaskManager.Core.Models;

namespace TaskManager.WPF
{
    public partial class AddEditTaskWindow : Window
    {
        public TaskItem TaskItem { get; private set; }
        private bool _isEditMode = false;

        public AddEditTaskWindow()
        {
            InitializeComponent();
            lblTitle.Text = "Добавить задачу";
            dpDueDate.SelectedDate = DateTime.Now.AddDays(7);
            TaskItem = new TaskItem();
        }

        public AddEditTaskWindow(TaskItem task)
        {
            InitializeComponent();
            _isEditMode = true;
            lblTitle.Text = "Редактировать задачу";

            txtTitle.Text = task.Title;
            txtDescription.Text = task.Description;
            dpDueDate.SelectedDate = task.DueDate;
            chkImportant.IsChecked = task.IsImportant;

            cmbPriority.SelectedItem = task.Priority.ToString();
            cmbStatus.SelectedItem = task.Status.ToString();

            TaskItem = task;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название задачи!", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!dpDueDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите срок выполнения!", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            TaskItem.Title = txtTitle.Text;
            TaskItem.Description = txtDescription.Text;
            TaskItem.DueDate = dpDueDate.SelectedDate.Value;
            TaskItem.IsImportant = chkImportant.IsChecked ?? false;

            if (cmbPriority.SelectedItem is string priorityStr)
            {
                TaskItem.Priority = (TaskPriority)Enum.Parse(typeof(TaskPriority), priorityStr);
            }

            if (cmbStatus.SelectedItem is string statusStr)
            {
                TaskItem.Status = (TaskState)Enum.Parse(typeof(TaskState), statusStr);
            }

            if (!_isEditMode)
            {
                TaskItem.Status = TaskState.Новая;
            }

            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}