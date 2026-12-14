using System;
using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

using AGLN_Tamagotchi.Model;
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

            Player player = new()
            {
                items = new List<Item> { new Pizza(), new Crack() },
                tamagotchi = new PunPun()
            };

            Window window = new();
            window.Add(new TamagotchiView(player));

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
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=tamagotchi.db")
            .Options;

        AppDbContext db = new AppDbContext(options);
        db.Database.Migrate();

        return db;
    }
}



