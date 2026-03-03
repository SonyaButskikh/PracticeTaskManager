using PracticeTaskManager.Domain.Enums;
using PracticeTaskManager.Infrastructure.Services;
using PracticeTaskManager.Tests.Helpers;
using Xunit;

namespace PracticeTaskManager.Tests;

public class TaskServiceTests
{
    [Fact]
    public async Task Create_Should_Save_Task()
    {
        var (db, conn) = TestDbFactory.CreateDb();
        await using var _ = db;
        await using var __ = conn;

        var service = new TaskService(db);

        var id = await service.CreateAsync("Task 1", "Desc", WorkStatus.New, null);

        var loaded = await service.GetByIdAsync(id);
        Assert.NotNull(loaded);
        Assert.Equal("Task 1", loaded!.Name);
        Assert.Equal(WorkStatus.New, loaded.Status);
    }

    [Fact]
    public async Task Update_Should_Change_Fields()
    {
        var (db, conn) = TestDbFactory.CreateDb();
        await using var _ = db;
        await using var __ = conn;

        var service = new TaskService(db);

        var id = await service.CreateAsync("Old", "OldDesc", WorkStatus.New, null);

        await service.UpdateAsync(id, "New", "NewDesc", WorkStatus.Done, null);

        var loaded = await service.GetByIdAsync(id);
        Assert.NotNull(loaded);
        Assert.Equal("New", loaded!.Name);
        Assert.Equal("NewDesc", loaded.Description);
        Assert.Equal(WorkStatus.Done, loaded.Status);
    }

    [Fact]
    public async Task Delete_Should_Remove_Task()
    {
        var (db, conn) = TestDbFactory.CreateDb();
        await using var _ = db;
        await using var __ = conn;

        var service = new TaskService(db);

        var id = await service.CreateAsync("Task 1", null, WorkStatus.New, null);

        await service.DeleteAsync(id);

        var loaded = await service.GetByIdAsync(id);
        Assert.Null(loaded);
    }

    [Fact]
    public async Task GetList_Should_Filter_By_Status()
    {
        var (db, conn) = TestDbFactory.CreateDb();
        await using var _ = db;
        await using var __ = conn;

        var service = new TaskService(db);

        await service.CreateAsync("Task A", null, WorkStatus.New, null);
        await service.CreateAsync("Task B", null, WorkStatus.Done, null);
        await service.CreateAsync("Task C", null, WorkStatus.Done, null);

        var result = await service.GetListAsync(new PracticeTaskManager.Application.Models.TaskListQuery
        {
            Status = WorkStatus.Done,
            PageNumber = 1,
            PageSize = 10
        });

        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, x => Assert.Equal(WorkStatus.Done, x.Status));
    }

    [Fact]
    public async Task GetList_Should_Search_By_Name()
    {
        var (db, conn) = TestDbFactory.CreateDb();
        await using var _ = db;
        await using var __ = conn;

        var service = new TaskService(db);

        await service.CreateAsync("Buy milk", null, WorkStatus.New, null);
        await service.CreateAsync("Read book", null, WorkStatus.New, null);

        var result = await service.GetListAsync(new PracticeTaskManager.Application.Models.TaskListQuery
        {
            Search = "milk",
            PageNumber = 1,
            PageSize = 10
        });

        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Buy milk", result.Items[0].Name);
    }

    [Fact]
    public async Task GetList_Should_Page()
    {
        var (db, conn) = TestDbFactory.CreateDb();
        await using var _ = db;
        await using var __ = conn;

        var service = new TaskService(db);

        for (int i = 1; i <= 25; i++)
            await service.CreateAsync($"Task {i}", null, WorkStatus.New, null);

        var page1 = await service.GetListAsync(new PracticeTaskManager.Application.Models.TaskListQuery
        {
            PageNumber = 1,
            PageSize = 10
        });

        var page3 = await service.GetListAsync(new PracticeTaskManager.Application.Models.TaskListQuery
        {
            PageNumber = 3,
            PageSize = 10
        });

        Assert.Equal(25, page1.TotalCount);
        Assert.Equal(10, page1.Items.Count);
        Assert.Equal(5, page3.Items.Count);
    }
}