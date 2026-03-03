using Microsoft.EntityFrameworkCore;
using PracticeTaskManager.Application.Dtos;
using PracticeTaskManager.Application.Interfaces;
using PracticeTaskManager.Application.Models;
using PracticeTaskManager.Domain.Entities;
using PracticeTaskManager.Domain.Enums;
using PracticeTaskManager.Infrastructure.Data;
using Serilog;

namespace PracticeTaskManager.Infrastructure.Services;

public sealed class TaskService : ITaskService
{
    private readonly AppDbContext _db;
    private readonly ILogger _log = Log.ForContext<TaskService>();

    public TaskService(AppDbContext db) => _db = db;

    public async Task<Guid> CreateAsync(string name, string? description, WorkStatus status, Guid? assigneeId, CancellationToken ct = default)
    {
        var task = new TaskItem(name, description, status, assigneeId);
        _db.TaskItems.Add(task);

        await _db.SaveChangesAsync(ct);

        _log.Information("Task created {TaskId} {Status} {Name}", task.Id, task.Status, task.Name);

        return task.Id;
    }

    public async Task UpdateAsync(Guid id, string name, string? description, WorkStatus status, Guid? assigneeId, CancellationToken ct = default)
    {
        var task = await _db.TaskItems.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (task is null)
        {
            _log.Warning("Task update requested but not found {TaskId}", id);
            return;
        }

        task.SetName(name);
        task.SetDescription(description);
        task.SetStatus(status);
        task.AssignTo(assigneeId);

        await _db.SaveChangesAsync(ct);

        _log.Information("Task updated {TaskId} {Status} {Name}", task.Id, task.Status, task.Name);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var task = await _db.TaskItems.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (task is null)
        {
            _log.Warning("Task delete requested but not found {TaskId}", id);
            return;
        }

        _db.TaskItems.Remove(task);
        await _db.SaveChangesAsync(ct);

        _log.Information("Task deleted {TaskId}", id);
    }

    public async Task<TaskItemDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _db.TaskItems
            .AsNoTracking()
            .Include(x => x.Assignee)
            .Where(x => x.Id == id)
            .Select(x => new TaskItemDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Status = x.Status,
                AssigneeId = x.AssigneeId,
                AssigneeName = x.Assignee != null ? x.Assignee.Name : null,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<PagedResult<TaskItemDto>> GetListAsync(TaskListQuery query, CancellationToken ct = default)
    {
        var q = _db.TaskItems
            .AsNoTracking()
            .Include(x => x.Assignee)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim();
            q = q.Where(x => x.Name.Contains(s) || (x.Description != null && x.Description.Contains(s)));
        }

        if (query.Status.HasValue)
            q = q.Where(x => x.Status == query.Status.Value);

        if (query.AssigneeId.HasValue)
            q = q.Where(x => x.AssigneeId == query.AssigneeId.Value);

        q = (query.SortBy, query.SortDesc) switch
        {
            ("CreatedAt", true) => q.OrderByDescending(x => x.CreatedAt),
            ("CreatedAt", false) => q.OrderBy(x => x.CreatedAt),
            ("Name", true) => q.OrderByDescending(x => x.Name),
            ("Name", false) => q.OrderBy(x => x.Name),
            ("UpdatedAt", false) => q.OrderBy(x => x.UpdatedAt),
            _ => q.OrderByDescending(x => x.UpdatedAt),
        };

        var total = await q.CountAsync(ct);

        var items = await q
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new TaskItemDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Status = x.Status,
                AssigneeId = x.AssigneeId,
                AssigneeName = x.Assignee != null ? x.Assignee.Name : null,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync(ct);

        return new PagedResult<TaskItemDto>
        {
            Items = items,
            TotalCount = total,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }
}