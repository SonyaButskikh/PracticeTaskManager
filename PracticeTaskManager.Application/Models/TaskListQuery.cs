using PracticeTaskManager.Domain.Enums;

namespace PracticeTaskManager.Application.Models;

public sealed class TaskListQuery
{
    public string? Search { get; init; }
    public WorkStatus? Status { get; init; }
    public Guid? AssigneeId { get; init; }

    public string SortBy { get; init; } = "UpdatedAt"; // UpdatedAt / CreatedAt / Name
    public bool SortDesc { get; init; } = true;

    public int PageNumber { get; init; } = 1; // 1-based
    public int PageSize { get; init; } = 10;
}