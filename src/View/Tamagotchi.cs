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
    public Player player;

    public TamagotchiView(ViewRouter viewRouter, Player player) : base()
    {
        this.player = player;

        components = new()
        {
            drawStats(viewRouter, player),
            new TextBox(viewRouter, ""),
            drawMainMenue(viewRouter, player),
            new Ascii("Dev", "CoolestGuy.txt")
            {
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
        return Stats.createStandardStats(window, player);
    }

    public static View drawInventory(ViewRouter router, Player player, View parent)
    {
        List<Button> buttons = new();
        foreach (Item item in player.items!)
        {
            Button button = new()
            {
                Title = item.name + $" ({item.itemType.ToString()})" ?? "Void",
                X = Pos.Center(),
                Y = Pos.Center(),
                Height = Dim.Auto(),
                Width = Dim.Auto()
            };

            button.Accepted += (_, _) =>
            {
                item.useItem(player);
                router.rerenderComponent(drawStats(router, player), 0);
            };
            buttons.Add(button);
        }

        return InventoryBox.createStandardInventory(router, buttons.ToArray(), parent);
    }

    public static View drawMainMenue(ViewRouter router, Player player)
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
            inventoryButton.Enabled = false;
            router.savePlayerData(player);
            View invent = drawInventory(router, player, inventoryButton);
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

        Button[] buttons = { fightButton, inventoryButton, sleepButton };

        return SelectBox.createStdSelectBox(router, buttons);
    }
}
