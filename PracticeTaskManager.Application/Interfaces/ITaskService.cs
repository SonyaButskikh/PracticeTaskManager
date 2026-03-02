using PracticeTaskManager.Application.Dtos;
using PracticeTaskManager.Application.Models;
using PracticeTaskManager.Domain.Enums;

namespace PracticeTaskManager.Application.Interfaces;

public interface ITaskService
{
    Task<Guid> CreateAsync(string name, string? description, WorkStatus status, Guid? assigneeId, CancellationToken ct = default);
    Task UpdateAsync(Guid id, string name, string? description, WorkStatus status, Guid? assigneeId, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    Task<TaskItemDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<TaskItemDto>> GetListAsync(TaskListQuery query, CancellationToken ct = default);
}