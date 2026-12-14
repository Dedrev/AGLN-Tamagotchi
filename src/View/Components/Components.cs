using System.Drawing;
using Terminal.Gui.Views;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Drawing;
using Terminal.Gui.Input;
using AGLN_Tamagotchi.Model;

namespace AGLN_Tamagotchi.Views.Components;

public class Boxes
{
    public static View Stats(Window window, Player player)
    {
        View view = new()
        {
            X = 2,
            Y = 2,
            Width = 30,
            Height = 30,
            CanFocus = true,
        };

        view.Border.LineStyle = LineStyle.Double;
        view.Border.Thickness = new Thickness(2);

        Label title = new()
        {
            X = Pos.Center(),
            Y = 0,
            CanFocus = false,
            Text = $"Tamagotchi | Level: {player.tamagotchi.level}",
        };

        Label Stats = new()
        {
            X = Pos.Left(view),
            Y = 2,
            CanFocus = false,
            Text =
              $"Name: {player.tamagotchi.name}\nLeben: {player.tamagotchi.health}\nHunger: {player.tamagotchi.hunger}\n",
        };
        ;
        view.Add(title, Stats);

        return view;
    }
}

public class Inventory : View
{

    public Inventory(Window window, Button[] buttons, int margin = 2)
    {
        this.Border.LineStyle = LineStyle.Double;
        this.Border.Thickness = new Thickness(2);

        // Content area larger than the 50x12 viewport so scrolling has room to move
        this.SetContentSize(new Size(50, 40));
        this.ViewportSettings |= ViewportSettingsFlags.HasVerticalScrollBar;

        this.MouseEvent += (_, e) =>
        {
            if (e.Flags.HasFlag(MouseFlags.WheeledUp))
            {
                this.ScrollVertical(-3);
                e.Handled = true;
            }
            else if (e.Flags.HasFlag(MouseFlags.WheeledDown))
            {
                this.ScrollVertical(3);
                e.Handled = true;
            }
        };

        Label title = new Label()
        {
            Title = "Inventar",
            X = Pos.Center(),
            Y = 0,
            Width = Dim.Auto(),
            Height = Dim.Auto()
        };


        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].Y = i + i + 2;
            buttons[i].X = margin + 4;
            this.Add(buttons[i]);
        }

        Button escape = new Button()
        {
            Title = "X",
            X = 0,
            Y = 0,
            Height = Dim.Auto(),
            Width = Dim.Auto()
        };
        escape.Accepted += (_, _) =>
        {
            window.Remove(this);
        };

        this.Add(escape, title);
    }

    public static Inventory createStandardInventory(Window window, Button[] buttons, int margin = 2)
    {
        return new(window, buttons, margin)
        {
            X = Pos.Center(),
            Y = 2,
            Width = 50,
            Height = 12
        };
    }
}

public class SelectBox : View
{
    public SelectBox(Window window, Button[] buttons, int margin = 2)
    {
        this.Border.LineStyle = LineStyle.Double;
        this.Border.Thickness = new Thickness(2);

        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].Y = i + i;
            buttons[i].X = margin;
            this.Add(buttons[i]);
        }
    }

    public static SelectBox createStdSelectBox(Window window, Button[] buttons, int margin = 2)
    {
        return new(window, buttons, margin)
        {
            X = Pos.Left(window),
            Y = Pos.Center(),
            Width = Dim.Auto() + margin,
            Height = Dim.Auto(),
            CanFocus = false
        };
    }
}

public class TextBox : View
{
    public Label TextBoxLabel;

    public TextBox(Window window, string Text)
    {
        this.Border.LineStyle = LineStyle.Double;
        this.Border.Thickness = new Thickness(2);

        this.TextBoxLabel = new()
        {
            X = Pos.Center(),
            Y = Pos.Center(),
            CanFocus = false,
            Text = Text,
        };

        this.Add(this.TextBoxLabel);
    }

    public static TextBox createConversationTextbox(Window window, string Text)
    {
        return new TextBox(window, Text)
        {
            X = Pos.Center(),
            Y = Pos.AnchorEnd(),
            Width = window.Width,
            Height = 20,
            CanFocus = true,
        };
    }

    public void changeText(string text)
    {
        this.TextBoxLabel.Text = text;
    }
}
