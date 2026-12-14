
using Terminal.Gui.Views;
using Terminal.Gui.ViewBase;

using AGLN_Tamagotchi.Model;
using AGLN_Tamagotchi.Tools;
using AGLN_Tamagotchi.Views.Components;

namespace AGLN_Tamagotchi.Views;

public class BattleView
{
    public static Window render()
    {
        Window window = new()
        {
            Title = "Greeting App (Esc to quit)",
            X = 0,
            Y = 0,
            Width = Dim.Fill(),
            Height = Dim.Fill()
        };

        Player player = new()
        {
            items = new List<Item> { new Pizza(), new Crack() },
            tamagotchi = new Model.PunPun()
        };

        PunPun punpun = new();

        View stats = drawStats(window, player);

        View textBox = Boxes.TextBox(window);

        View selectBox = drawMainMenue(window, player, punpun);

        Ascii ascii = new("Dev", "CoolestGuy.txt")
        {
            X = Pos.Center() - 50,
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto()
        };

        Ascii asciiEnemy = new("Dev", "CoolestGuy.txt")
        {
            X = Pos.Center() + 50,
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto()
        };

        // TextField nameInput = new()
        // {
        //     X = Pos.Right(nameLabel) + 1,
        //     Y = Pos.Top(nameLabel),
        //     Width = Dim.Fill(2)
        // };

        // Label statusLabel = new()
        // {
        //     Text = "Enter your name and press Greet.",
        //     X = 2,
        //     Y = Pos.Bottom(nameLabel) + 2
        // };
        //
        // Button greetButton = new()
        // {
        //     Text = "Greet",
        //     X = Pos.Center(),
        //     Y = Pos.Bottom(statusLabel),
        // };
        //
        // greetButton.Accepted += (_, _) =>
        // {
        //     string name = string.IsNullOrWhiteSpace(nameInput.Text) ? "developer" : nameInput.Text;
        //     statusLabel.Text = $"Hello, {name}!";
        // };

        // window.Add(nameLabel, nameInput, statusLabel, greetButton);
        window.Add(ascii, textBox, selectBox, stats, asciiEnemy);
        return window;
    }

    public static View drawStats(Window window, Player player)
    {
        return Boxes.Stats(window, player);
    }

    public static View drawInventory(Window window, Player player)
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
                window.Add(new Label
                {
                    Title = player.tamagotchi!.hunger.ToString(),
                    X = 0,
                    Y = Pos.Center(),
                    Height = Dim.Auto(),
                    Width = Dim.Auto()
                });
            };
            buttons.Add(button);
        }
        View Inventory = Boxes.Inventory(window, buttons.ToArray());

        return Inventory;
    }

    public static View drawMainMenue(Window window, Player player, Model.Tamagotchi enemy)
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
            View invent = drawAttackMenue(window, player, enemy);
            window.Add(invent);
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
            View invent = BattleView.drawAttackMenue(window, player, enemy);
            window.Add(invent);
        };


        Button[] buttons = { attackButton, inventoryButton };

        return Boxes.SelectBox(window, buttons);
    }

    public static View drawAttackMenue(Window window, Player player, Model.Tamagotchi enemy)
    {
        List<Button> buttons = new();
        foreach (Attack attack in player.tamagotchi.attacks)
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
                player.tamagotchi.attack(enemy, attack);
                window.Add(new Label
                {
                    Title = player.tamagotchi!.hunger.ToString(),
                    X = 0,
                    Y = Pos.Center(),
                    Height = Dim.Auto(),
                    Width = Dim.Auto()
                });
            };
            buttons.Add(button);
        }

        return Boxes.SelectBox(window, buttons.ToArray());
    }
}
