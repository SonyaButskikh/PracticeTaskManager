using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PracticeTaskManager.Infrastructure.Data;
using PracticeTaskManager.Infrastructure.Services;
using PracticeTaskManager.UI.ViewModels;
using Serilog;
using Serilog.Formatting.Compact;
using System.Windows;

namespace PracticeTaskManager.UI;

public partial class App : System.Windows.Application
{
    public static IHost AppHost { get; private set; } = null!;

    public App()
    {
        // Логи:
        // 1) debug-.txt (человекочитаемый)
        // 2) structured-.json (структурный)
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File("logs/debug-.txt", rollingInterval: RollingInterval.Day)
            .WriteTo.File(new CompactJsonFormatter(), "logs/structured-.json", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        AppHost = Host.CreateDefaultBuilder()
            .UseSerilog() // подключаем Serilog к Host
            .ConfigureServices((context, services) =>
            {
                services.AddDbContext<AppDbContext>(opt =>
                    opt.UseSqlite("Data Source=practice.db"));

                services.AddScoped<PracticeTaskManager.Application.Interfaces.ITaskService, TaskService>();

                services.AddTransient<MainViewModel>();
                services.AddTransient<MainWindow>();
            })
            .Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        await AppHost.StartAsync();

        using (var scope = AppHost.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.MigrateAsync();
        }

        var mainWindow = AppHost.Services.GetRequiredService<MainWindow>();
        mainWindow.Show();

        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await AppHost.StopAsync();
        Log.CloseAndFlush(); // важно: закрыть лог
        AppHost.Dispose();
        base.OnExit(e);
    }
}