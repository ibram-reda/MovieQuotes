namespace MovieQuotes.UI.Services;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MovieQuotes.Infrastructure;
using System;
using System.IO;

public static class DatabaseMigrationService
{
    public static void Apply(string connectionString)
    {
        var dataSource = new SqliteConnectionStringBuilder(connectionString).DataSource;
        if (!string.IsNullOrWhiteSpace(dataSource) &&
            dataSource != ":memory:" &&
            !dataSource.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
        {
            var databaseDirectory = Path.GetDirectoryName(Path.GetFullPath(dataSource));
            if (!string.IsNullOrEmpty(databaseDirectory))
                Directory.CreateDirectory(databaseDirectory);
        }

        var options = new DbContextOptionsBuilder<MovieQuotesDbContext>()
            .UseSqlite(connectionString)
            .Options;

        using var context = new MovieQuotesDbContext(options);
        context.Database.Migrate();
    }
}
