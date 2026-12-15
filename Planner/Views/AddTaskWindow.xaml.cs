using System;
using System.Windows;
using System.Windows.Controls;
using Planner.Models;

namespace Planner.Views
{
    public partial class AddTaskWindow : Window
    {
        public Task NewTask { get; private set; }

        public bool IsConfirmed { get; private set; }

        private bool _isEditMode;
        private int _taskId;

        // конструктор для добавления новой задачи
        public AddTaskWindow()
        {
            InitializeComponent();
            _isEditMode = false;
            _taskId = 0;
            DueDatePicker.SelectedDate = DateTime.Now.AddDays(1);
        }

        // конструктор для редактирования существующей задачи
        public AddTaskWindow(Task taskToEdit)
        {
            InitializeComponent();
            _taskId = taskToEdit.Id;
            Title = "Редактировать задачу";
            FormTitle.Text = "Редактировать задачу";

            TitleTextBox.Text = taskToEdit.Title;
            DescriptionTextBox.Text = taskToEdit.Description;
            DueDatePicker.SelectedDate = taskToEdit.DueDate;
            PriorityComboBox.SelectedIndex = (int)taskToEdit.Priority;
        }

        // кнопка "Добавить"
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Введите заголовок задачи", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DueDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите срок выполнения", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ComboBoxItem selectedPriority = (ComboBoxItem)PriorityComboBox.SelectedItem;
            int priorityValue = int.Parse(selectedPriority.Tag.ToString());
            Priority priority = (Priority)priorityValue;

            // создание задачи
            NewTask = new Task(
                _taskId,
                TitleTextBox.Text.Trim(),
                DescriptionTextBox.Text.Trim(),
                DueDatePicker.SelectedDate.Value,
                priority
            );

            IsConfirmed = true;
            this.Close();
        }

        // кнопка "Отмена"
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            IsConfirmed = false;
            this.Close();
        }
    }
}