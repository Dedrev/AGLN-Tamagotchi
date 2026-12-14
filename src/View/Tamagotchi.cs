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

    public static View drawInventory(ViewRouter router, Player player)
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
        return InventoryBox.createStandardInventory(router, buttons.ToArray());
    }

    public static View drawMainMenue(ViewRouter router, Player player)
    {
        Button playButton = new()
        {
            Title = "Keampfen",
            X = Pos.Center(),
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto()
        };

        Button feedButton = new()
        {
            Title = "Fuettern",
            X = Pos.Center(),
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto()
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
            View invent = drawInventory(router, player);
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

        Button[] buttons = { feedButton, inventoryButton, sleepButton };

        return SelectBox.createStdSelectBox(router, buttons);
    }
}
