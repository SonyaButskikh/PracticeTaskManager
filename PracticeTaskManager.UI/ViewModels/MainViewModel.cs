using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PracticeTaskManager.Application.Dtos;
using PracticeTaskManager.Application.Interfaces;
using PracticeTaskManager.Application.Models;
using PracticeTaskManager.Domain.Enums;
using System.Collections.ObjectModel;
using System.Windows;

namespace PracticeTaskManager.UI.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly ITaskService _taskService;

    public ObservableCollection<TaskItemDto> Tasks { get; } = new();

    private TaskItemDto? _selectedTask;
    public TaskItemDto? SelectedTask
    {
        get => _selectedTask;
        set => SetProperty(ref _selectedTask, value);
    }

    private string? _searchText;
    public string? SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    // ===== ФИЛЬТР ПО СТАТУСУ =====
    private WorkStatus? _statusFilter;
    public WorkStatus? StatusFilter
    {
        get => _statusFilter;
        set => SetProperty(ref _statusFilter, value);
    }

    // null = "Все"
    public IReadOnlyList<WorkStatus?> StatusFilterItems { get; } =
        new WorkStatus?[] { null, WorkStatus.New, WorkStatus.InProgress, WorkStatus.Done };

    private int _pageNumber = 1;
    public int PageNumber
    {
        get => _pageNumber;
        set => SetProperty(ref _pageNumber, value);
    }

    private int _totalPages = 1;
    public int TotalPages
    {
        get => _totalPages;
        set => SetProperty(ref _totalPages, value);
    }

    public IAsyncRelayCommand LoadCommand { get; }
    public IAsyncRelayCommand CreateCommand { get; }
    public IAsyncRelayCommand NextPageCommand { get; }
    public IAsyncRelayCommand PrevPageCommand { get; }
    public IAsyncRelayCommand DeleteCommand { get; }
    public IAsyncRelayCommand EditCommand { get; }

    public MainViewModel(ITaskService taskService)
    {
        _taskService = taskService;

        LoadCommand = new AsyncRelayCommand(LoadAsync);
        CreateCommand = new AsyncRelayCommand(CreateAsync);
        NextPageCommand = new AsyncRelayCommand(NextPageAsync);
        PrevPageCommand = new AsyncRelayCommand(PrevPageAsync);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync);
        EditCommand = new AsyncRelayCommand(EditAsync);
    }

    public async Task LoadAsync()
    {
        var result = await _taskService.GetListAsync(new TaskListQuery
        {
            Search = SearchText,
            Status = StatusFilter,        // ← ВОТ ТУТ ФИЛЬТР
            PageNumber = PageNumber,
            PageSize = 10
        });

        Tasks.Clear();
        foreach (var item in result.Items)
            Tasks.Add(item);

        TotalPages = result.TotalPages == 0 ? 1 : result.TotalPages;
        if (PageNumber > TotalPages) PageNumber = TotalPages;
    }

    public async Task CreateAsync()
    {
        var w = new PracticeTaskManager.UI.TaskEditWindow
        {
            Owner = System.Windows.Application.Current.MainWindow
            // StatusValue по умолчанию New (в самом окне)
        };

        if (w.ShowDialog() != true)
            return;

        await _taskService.CreateAsync(
            w.NameValue,
            w.DescriptionValue,
            w.StatusValue,     // ← БЕРЁМ ИЗ ОКНА
            null);

        await LoadAsync();
    }

    private async Task EditAsync()
    {
        if (SelectedTask == null)
            return;

        var w = new PracticeTaskManager.UI.TaskEditWindow
        {
            Owner = System.Windows.Application.Current.MainWindow,
            NameValue = SelectedTask.Name,
            DescriptionValue = SelectedTask.Description,
            StatusValue = SelectedTask.Status   // ← ПОДСТАВЛЯЕМ В ОКНО
        };

        if (w.ShowDialog() != true)
            return;

        await _taskService.UpdateAsync(
            SelectedTask.Id,
            w.NameValue,
            w.DescriptionValue,
            w.StatusValue,           // ← СОХРАНЯЕМ ИЗ ОКНА
            SelectedTask.AssigneeId);

        await LoadAsync();
    }

    private async Task NextPageAsync()
    {
        if (PageNumber >= TotalPages) return;
        PageNumber++;
        await LoadAsync();
    }

    private async Task PrevPageAsync()
    {
        if (PageNumber <= 1) return;
        PageNumber--;
        await LoadAsync();
    }

    private async Task DeleteAsync()
    {
        if (SelectedTask == null)
            return;

        var result = MessageBox.Show(
            "Удалить задачу?",
            "Подтверждение",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        await _taskService.DeleteAsync(SelectedTask.Id);
        await LoadAsync();
    }
}