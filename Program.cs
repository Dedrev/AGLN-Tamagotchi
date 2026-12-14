using System;
using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

using AGLN_Tamagotchi.Model;
using AGLN_Tamagotchi.Data;
using AGLN_Tamagotchi.Controller;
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

            ViewRouter viewRouter = new(db)
            {
                Title = "Test",
                X = 0,
                Y = 0,
                Width = Dim.Fill(),
                Height = Dim.Fill()
            };

            viewRouter.windows = defineRoutes(db, player, viewRouter);

            viewRouter.renderRoute("Tamagotchi");

            app.Run(viewRouter);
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

    private static Dictionary<string, WindowView> defineRoutes(AppDbContext dbContext, Player player, ViewRouter router)
      => new()
      {
          // Main View
          ["Tamagotchi"] = new TamagotchiView(router, player),
          // {
          //     X = 0,
          //     Y = 0,
          //     Width = Dim.Fill(),
          //     Height = Dim.Fill(),
          // },

          ["Battle"] = new TamagotchiView(router, player),
      };


}



