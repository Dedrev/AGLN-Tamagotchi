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

            Player player = initSave(db);

            TimeSpan elapsed = DateTime.UtcNow - player.LastUpdatedAt;
            player.activeTamagotchi.applyNegligence(elapsed.Days);

            ViewRouter viewRouter = new(db)
            {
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

    private static Player initSave(AppDbContext db)
    {
        Player? player = db.Players.Include(p => p.tamagotchis).ThenInclude(p => p.attacks).Include(p => p.items).FirstOrDefault();
        if (player != null)
            return player;

        player = new()
        {
            items = new List<Item> { new AnimeFigure(), new Belt(), new Crack(), new Alcohol(), new Gun() },
            tamagotchis = new(){
                  new RandomTamagotchi(new PunPun())
                }
        };

        db.Players.Add(player);
        db.SaveChanges();

        return player;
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
          ["Battle"] = new BattleView(router, player),
      };
}
