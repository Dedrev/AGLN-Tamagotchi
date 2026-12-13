using Terminal.Gui.Views;
using Terminal.Gui.ViewBase;

using AGLN_Tamagotchi.Tools;
using AGLN_Tamagotchi.Views.Components;

namespace AGLN_Tamagotchi.Views;

public class TamagotchiView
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



        View textBox = Boxes.TextBox(window);

        View selectBox = drawMainMenue(window);

        Ascii ascii = new("Dev", "CoolestGuy.txt")
        {
            X = Pos.Center(),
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
        window.Add(ascii, textBox, selectBox);
        return window;
    }

    public static View drawInventory(Window window)
    {

    }

    public static View drawMainMenue(Window window)
    {
        Button Play = new()
        {
            Title = "Fuettern",
            X = Pos.Center(),
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto()
        };
        Button Inventory = new()
        {
            Title = "Inventar",
            X = Pos.Center(),
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto()
        };
        Button Sleep = new()
        {
            Title = "Fuettern",
            X = Pos.Center(),
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto()
        };

        Button[] buttons = { Play, Inventory, Sleep };

        return Boxes.SelectBox(window, buttons);
    }
}
