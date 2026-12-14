using Terminal.Gui.App;
using Terminal.Gui.Views;
using Terminal.Gui.ViewBase;

using AGLN_Tamagotchi.Data;
using AGLN_Tamagotchi.Controller;
using AGLN_Tamagotchi.Model;
using AGLN_Tamagotchi.Views.Components;
using AGLN_Tamagotchi.Views.Components.Boxes;

namespace AGLN_Tamagotchi.Views;

public class BattleView : WindowView
{
    public Player player;

    public BattleView(ViewRouter viewRouter, Player player) : base()
    {
        this.player = player;

        Model.Tamagotchi enemy = new PunPun();

        components = new()
        {
            drawStats(viewRouter, player),
            new TextBox(viewRouter, ""),
            drawMainMenue(viewRouter, player, enemy),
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
            if ((item.itemType & State.ItemType.Fight) == 0)
                continue;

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

    public static View drawMainMenue(ViewRouter router, Player player, Model.Tamagotchi enemy)
    {
        Button attackButton = new()
        {
            Title = "Attackieren",
            X = Pos.Center(),
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto()
        };

        attackButton.Accepted += (_, _) =>
        {
            router.rerenderComponent(drawAttackMenue(router, player, enemy), 2);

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
            router.rerenderComponent(drawStats(router, player), 0);
        };

        Button[] buttons = { attackButton, inventoryButton, sleepButton };

        return SelectBox.createStdSelectBox(router, buttons);
    }

    public static View drawAttackMenue(Window window, Player player, Model.Tamagotchi enemy)
    {
        List<Button> buttons = new();
        foreach (Attack attack in player.activeTamagotchi.attacks)
        {
            Button button = new()
            {
                Title = attack.name + $" ({attack.elementType.ToString()})" ?? "Void",
                X = Pos.Center(),
                Y = Pos.Center(),
                Height = Dim.Auto(),
                Width = Dim.Auto()
            };

            button.Accepted += (_, _) =>
            {
                player.activeTamagotchi.attack(enemy, attack);
                window.Add(new Label
                {
                    Title = player.activeTamagotchi.hunger.ToString(),
                    X = 0,
                    Y = Pos.Center(),
                    Height = Dim.Auto(),
                    Width = Dim.Auto()
                });
            };
            buttons.Add(button);
        }

        return SelectBox.createStdSelectBox(window, buttons.ToArray());
    }
}
