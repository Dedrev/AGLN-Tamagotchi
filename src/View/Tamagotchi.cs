using Terminal.Gui.App;
using Terminal.Gui.Views;
using Terminal.Gui.ViewBase;

using AGLN_Tamagotchi.Data;
using AGLN_Tamagotchi.Controller;
using AGLN_Tamagotchi.Model;
using AGLN_Tamagotchi.Views.Components;
using AGLN_Tamagotchi.Views.Components.Boxes;

namespace AGLN_Tamagotchi.Views;

public class TamagotchiView : WindowView
{

    public ViewRouter router;
    public Player player;

    public TamagotchiView(ViewRouter viewRouter, Player player) : base()
    {
        this.router = viewRouter;
        this.player = player;

        components = new()
        {
            drawStats(viewRouter, player),
            new TextBox(viewRouter, ""),
            drawMainMenue(),
            new Label
            {
              Text =player.activeTamagotchi.asciiArt,
                X = Pos.Center(),
                Y = Pos.Center(),
                Height = Dim.Auto(),
                Width = Dim.Auto(),
            },
        };

        foreach (View component in components)
            this.Add(component);
    }

    override
    public void refresh()
    {
        this.RemoveAll();
        components = new()
        {
            drawStats(router, player),
            new TextBox(router, ""),
            drawMainMenue(),
            new Label
            {
              Text =player.activeTamagotchi.asciiArt,
                X = Pos.Center(),
                Y = Pos.Center(),
                Height = Dim.Auto(),
                Width = Dim.Auto(),
            },
        };
        foreach (View component in components)
            this.Add(component);
    }

    public static View drawStats(Window window, Player player)
    {
        return Stats.createStandardStats(window, player.activeTamagotchi);
    }

    public View drawInventory(View parent)
    {
        List<Button> buttons = new();
        foreach (Item item in player.items!)
        {
            Button button = new()
            {
                Title = item.name + $" ({item.name.ToString()}) x {item.count}",
                X = Pos.Center(),
                Y = Pos.Center(),
                Height = Dim.Auto(),
                Width = Dim.Auto()
            };

            button.Accepted += (_, _) =>
            {
                item.useItem(player);
                File.AppendAllLines("game.log", player.items.Select(i => $"{i.name}"));
                router.rerenderComponent(drawStats(router, player), 0);
            };
            buttons.Add(button);
        }

        return InventoryBox.createStandardInventory(router, buttons.ToArray(), parent);
    }

    public View drawMainMenue()
    {
        Button fightButton = new()
        {
            Title = "Keampfen",
            X = Pos.Center(),
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto()
        };
        fightButton.Accepted += (_, _) =>
        {
            router.savePlayerData(player);
            router.renderRoute("Battle");
        };
        Button playButton = new()
        {
            Title = "Spielen",
            X = Pos.Center(),
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto()
        };
        playButton.Accepted += (_, _) =>
        {
            player.activeTamagotchi.play(25);
            player.activeTamagotchi.sleepyness += 15;
            router.rerenderComponent(drawStats(router, player), 0);
        };

        Button inventoryButton = new()
        {
            Title = "Inventar",
            X = Pos.Center(),
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto()
        };
        inventoryButton.Accepted += (_, _) =>
        {
            View invent = drawInventory(inventoryButton);
            router.savePlayerData(player);
            router.Add(invent);
        };
        Button sleepButton = new()
        {
            Title = "Schlafen",
            X = Pos.Center(),
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto()
        };
        sleepButton.Accepted += (_, _) =>
        {
            player.activeTamagotchi.sleep();
            router.savePlayerData(player);
            router.rerenderComponent(drawStats(router, player), 0);
        };

        Button[] buttons = { fightButton, playButton, inventoryButton, sleepButton };

        return SelectBox.createStdSelectBox(router, buttons);
    }
}
