using System.Collections.Generic;
using System.Windows;
using PracticeTaskManager.Domain.Enums;

namespace PracticeTaskManager.UI;

public partial class TaskEditWindow : Window
{
    public string NameValue { get; set; } = "";
    public string? DescriptionValue { get; set; }

    public List<WorkStatus> StatusItems { get; } = new() { WorkStatus.New, WorkStatus.InProgress, WorkStatus.Done };
    public WorkStatus StatusValue { get; set; } = WorkStatus.New;

    public TaskEditWindow()
    {
        InitializeComponent();
        DataContext = this;
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameValue) || NameValue.Trim().Length < 3)
        {
            MessageBox.Show("Название должно быть минимум 3 символа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
    }
}