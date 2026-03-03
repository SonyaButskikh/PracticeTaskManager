using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PracticeTaskManager.Infrastructure.Data;

namespace PracticeTaskManager.Tests.Helpers;

public static class TestDbFactory
{
    public static (AppDbContext Db, SqliteConnection Conn) CreateDb()
    {
        var conn = new SqliteConnection("Data Source=:memory:");
        conn.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(conn)
            .Options;

        var db = new AppDbContext(options);
        db.Database.EnsureCreated();

        return (db, conn);
    }
}