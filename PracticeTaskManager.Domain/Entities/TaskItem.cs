using PracticeTaskManager.Domain.Common;
using PracticeTaskManager.Domain.Enums;
using PracticeTaskManager.Domain.Validation;

namespace PracticeTaskManager.Domain.Entities;

public sealed class TaskItem : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public WorkStatus Status { get; private set; } = WorkStatus.New;

    public Guid? AssigneeId { get; private set; }
    public User? Assignee { get; private set; }

    private TaskItem() { } // для EF

    public TaskItem(string name, string? description, WorkStatus status = WorkStatus.New, Guid? assigneeId = null)
    {
        SetName(name);
        SetDescription(description);
        SetStatus(status);
        AssignTo(assigneeId);
    }

    public void SetName(string name)
    {
        name = (name ?? string.Empty).Trim();

        if (name.Length < 3 || name.Length > 50)
            throw new DomainValidationException("TaskItem.Name должен быть от 3 до 50 символов.");

        Name = name;
    }

    public void SetDescription(string? description)
    {
        description = description?.Trim();

        if (description is not null && description.Length > 255)
            throw new DomainValidationException("TaskItem.Description должен быть не длиннее 255 символов.");

        Description = string.IsNullOrWhiteSpace(description) ? null : description;
    }

    public void SetStatus(WorkStatus status) => Status = status;

    public void AssignTo(Guid? userId) => AssigneeId = userId;
}