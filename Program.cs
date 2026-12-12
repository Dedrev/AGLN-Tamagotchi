using System;
using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

using AGLN_Tamagotchi.Data;
using AGLN_Tamagotchi.Views;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

internal class Program
{
    private static void Main(string[] args)
    {
        try
        {
            using AppDbContext db = initDatabase();
            using IApplication app = Application.Create();
            app.Init();

            Window window = TamagotchiView.render();

            app.Run(window);
        }
        catch (Exception ex)
        {
            File.AppendAllText("game.log", $"[MainCatch] {ex}\n\n");
        }
    }

    // Migrates Migrations and Creates DatabaseConnection Handler
    private static AppDbContext initDatabase()
    {
        var dataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AGLN-Tamagotchi"
        );
        Directory.CreateDirectory(dataDir);

        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(dataDir, "tamagotchi.db")
        }.ToString();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connectionString)
            .Options;

        AppDbContext db = new AppDbContext(options);
        db.Database.Migrate();

        return db;
    }
}



