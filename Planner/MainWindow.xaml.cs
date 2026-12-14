using Planner.Models;
using Planner.Interfaces;
using Planner.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Linq;

namespace Planner
{
    public partial class MainWindow : Window
    {
        private ITaskService _taskService;
        private List<Task> _allTasks;
        private List<Task> _displayedTasks;

        public MainWindow()
        {
            InitializeComponent();

            // путь к папке Data
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataFolder = Path.Combine(baseDir, "..", "..", "..", "Data");

            dataFolder = Path.GetFullPath(dataFolder);

            Directory.CreateDirectory(dataFolder);

            string filePath = Path.Combine(dataFolder, "tasks.json");

            _taskService = new TaskService(filePath);
            _taskService.LoadTasks();
            _allTasks = _taskService.GetAllTasks();

            if (_allTasks.Count == 0)
            {
                _taskService.AddTask("Купить продукты", "Молоко, хлеб", DateTime.Now.AddDays(1), Priority.Высокий);
                _taskService.AddTask("Сделать домашку", "По программированию", DateTime.Now.AddDays(3), Priority.Средний);
                _taskService.AddTask("Позвонить маме", "", DateTime.Now.AddDays(7), Priority.Низкий);
                _taskService.SaveTasks();
                _allTasks = _taskService.GetAllTasks();
            }

            _displayedTasks = new List<Task>(_allTasks);
            UpdateTaskList();

            this.Closing += MainWindow_Closing;

            System.Diagnostics.Debug.WriteLine($"=== Путь к файлу: {filePath} ===");
        }

        private void UpdateTaskList()
        {
            TasksDataGrid.ItemsSource = _displayedTasks;
            TitleTextBlock.Text = $"Мои задачи ({_displayedTasks.Count} из {_allTasks.Count})";
        }

        private void ApplyFilter()
        {
            if (_taskService == null || _allTasks == null) return;

            ComboBoxItem selectedStatus = (ComboBoxItem)StatusFilterComboBox.SelectedItem;
            if (selectedStatus == null) return;

            string statusText = selectedStatus.Content.ToString();
            List<Task> filtered;

            if (statusText == "Все")
            {
                filtered = new List<Task>(_allTasks);
            }
            else
            {
                TaskStatus status = ParseStatus(statusText);
                filtered = _taskService.FilterByStatus(status);
            }

            ComboBoxItem selectedSort = (ComboBoxItem)SortComboBox.SelectedItem;
            if (selectedSort != null)
            {
                string sortText = selectedSort.Content.ToString();
                switch (sortText)
                {
                    case "По дате (возр.)":
                        filtered = filtered.OrderBy(t => t.DueDate).ToList();
                        break;
                    case "По дате (убыв.)":
                        filtered = filtered.OrderByDescending(t => t.DueDate).ToList();
                        break;
                    case "По приоритету (возр.)":
                        filtered = filtered.OrderBy(t => t.Priority).ToList();
                        break;
                    case "По приоритету (убыв.)":
                        filtered = filtered.OrderByDescending(t => t.Priority).ToList();
                        break;
                }
            }

            _displayedTasks = filtered;
            UpdateTaskList();
        }

        private void ApplySorting()
        {
            ApplyFilter();
        }

        private TaskStatus ParseStatus(string statusText)
        {
            switch (statusText)
            {
                case "Запланировано": return TaskStatus.Запланировано;
                case "В процессе": return TaskStatus.ВПроцессе;
                case "Выполнено": return TaskStatus.Выполнено;
                case "Отложено": return TaskStatus.Отложено;
                default: return TaskStatus.Запланировано;
            }
        }

        private void StatusFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_taskService == null) return;  

            if (StatusFilterComboBox.SelectedItem != null)
            {
                ApplyFilter();
            }
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_taskService == null) return;  

            if (SortComboBox.SelectedItem != null)
            {
                ApplySorting();
            }
        }


        // кнопка "Добавить задачу"
        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            // Создаём окно добавления задачи
            var addWindow = new Planner.Views.AddTaskWindow();
            addWindow.Owner = this;
            addWindow.ShowDialog();

            // Если пользователь нажал "Добавить"
            if (addWindow.IsConfirmed && addWindow.NewTask != null)
            {
                _taskService.AddTask(
                    addWindow.NewTask.Title,
                    addWindow.NewTask.Description,
                    addWindow.NewTask.DueDate,
                    addWindow.NewTask.Priority
                );

                _taskService.SaveTasks();
                _allTasks = _taskService.GetAllTasks();
                ApplyFilter();

                MessageBox.Show("Задача добавлена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // кнопка "Редактировать задачу"
        private void EditTaskButton_Click(object sender, RoutedEventArgs e)
        {
            Task selectedTask = (Task)TasksDataGrid.SelectedItem;

            if (selectedTask == null)
            {
                MessageBox.Show("Выберите задачу для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var editWindow = new Planner.Views.AddTaskWindow(selectedTask);
            editWindow.Owner = this;
            editWindow.ShowDialog();

            if (editWindow.IsConfirmed && editWindow.NewTask != null)
            {
                _taskService.UpdateTask(
                    editWindow.NewTask.Id,
                    editWindow.NewTask.Title,
                    editWindow.NewTask.Description,
                    editWindow.NewTask.DueDate,
                    editWindow.NewTask.Priority
                );

                _taskService.SaveTasks();
                _allTasks = _taskService.GetAllTasks();
                ApplyFilter();

                MessageBox.Show("Задача обновлена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            Task selectedTask = (Task)TasksDataGrid.SelectedItem;

            if (selectedTask == null)
            {
                MessageBox.Show("Выберите задачу для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Удалить задачу \"{selectedTask.Title}\"?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return; 
            }

            _taskService.RemoveTask(selectedTask.Id);
            _taskService.SaveTasks();

            _allTasks = _taskService.GetAllTasks();
            ApplyFilter();

            MessageBox.Show("Задача удалена", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void MarkCompletedButton_Click(object sender, RoutedEventArgs e)
        {
            Task selectedTask = (Task)TasksDataGrid.SelectedItem;

            if (selectedTask != null)
            {
                _taskService.UpdateTaskStatus(selectedTask.Id, TaskStatus.Выполнено);
                _taskService.SaveTasks();

                _allTasks = _taskService.GetAllTasks();
                ApplyFilter();

                MessageBox.Show("Задача отмечена как выполненная", "Успех");
            }
            else
            {
                MessageBox.Show("Выберите задачу", "Внимание");
            }
        }

        private void MarkPostponedButton_Click(object sender, RoutedEventArgs e)
        {
            Task selectedTask = (Task)TasksDataGrid.SelectedItem;

            if (selectedTask != null)
            {
                _taskService.UpdateTaskStatus(selectedTask.Id, TaskStatus.Отложено);
                _taskService.SaveTasks();

                _allTasks = _taskService.GetAllTasks();
                ApplyFilter();

                MessageBox.Show("Задача отложена", "Успех");
            }
            else
            {
                MessageBox.Show("Выберите задачу", "Внимание");
            }
        }

        // сохранение при закрытии окна
        private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (_taskService != null)
            {
                _taskService.SaveTasks();
                System.Diagnostics.Debug.WriteLine("Задачи сохранены при закрытии");
            }
        }

        // кнопка "Сохранить"
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (_taskService != null)
            {
                _taskService.SaveTasks();
                MessageBox.Show("Задачи сохранены в файл", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                System.Diagnostics.Debug.WriteLine("Задачи сохранены вручную");
            }
        }

        // кнопка "Загрузить"
        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            if (_taskService != null)
            {
                _taskService.LoadTasks();
                _allTasks = _taskService.GetAllTasks();
                _displayedTasks = new List<Task>(_allTasks);
                ApplyFilter();
                MessageBox.Show($"Загружено задач: {_allTasks.Count}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                System.Diagnostics.Debug.WriteLine($"Задачи загружены: {_allTasks.Count} шт.");
            }
        }

        // раскраска строки в зависимости от статуса и срока
        private void TasksDataGrid_LoadingRow(object sender, System.Windows.Controls.DataGridRowEventArgs e)
        {
            Task task = e.Row.Item as Task;
            if (task == null) return;

            e.Row.Background = System.Windows.Media.Brushes.White;

            switch (task.Status)
            {
                case TaskStatus.Выполнено:
                    e.Row.Background = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(200, 240, 200));
                    break;

                case TaskStatus.Отложено:
                    e.Row.Background = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(255, 255, 200));
                    break;

                case TaskStatus.ВПроцессе:
                    e.Row.Background = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(200, 230, 255));
                    break;

                case TaskStatus.Запланировано:
                    if (task.DueDate < DateTime.Now.Date)
                    {
                        e.Row.Background = new System.Windows.Media.SolidColorBrush(
                            System.Windows.Media.Color.FromRgb(255, 200, 200));
                    }
                    break;
            }
        }

        private void TasksDataGrid_MouseDoubleClick(object sender, RoutedEventArgs e)
        {
            EditTaskButton_Click(sender, e);
        }

    }

}