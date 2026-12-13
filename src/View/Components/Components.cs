using System.Drawing;
using Terminal.Gui.Views;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Drawing;
using Terminal.Gui.Input;
using AGLN_Tamagotchi.Model;

namespace AGLN_Tamagotchi.Views.Components;

public class Boxes
{
    public static View TextBox(Window window)
    {
        View view = new()
        {
            X = Pos.Center(),
            Y = Pos.AnchorEnd(),
            Width = window.Width,
            Height = 20,
            CanFocus = true,
        };

        view.Border.LineStyle = LineStyle.Double;
        view.Border.Thickness = new Thickness(2);

        Label label = new()
        {
            X = Pos.Center(),
            Y = Pos.Center(),
            CanFocus = false,
            Text = "This is a fucking test",
        };

        view.Add(label);

        return view;
    }

    public static View SelectBox(Window window, Button[] buttons, int margin = 2)
    {
        View view = new()
        {
            X = Pos.Left(window),
            Y = Pos.Center(),
            Width = Dim.Auto() + margin,
            Height = Dim.Auto(),
            CanFocus = false
        };

        view.Border.LineStyle = LineStyle.Double;
        view.Border.Thickness = new Thickness(2);

        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].Y = i + i;
            buttons[i].X = margin;
            view.Add(buttons[i]);
        }

        return view;
    }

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
            Text = $"Name: {player.tamagotchi.name}\nLeben: {player.tamagotchi.health}\nHunger: {player.tamagotchi.hunger}",
        };
        ;
        view.Add(title, Stats);

        return view;
    }

    public static View Inventory(Window window, Button[] buttons, int margin = 2)
    {
        View panel = new()
        {
            X = Pos.Center(),
            Y = 2,
            Width = 50,
            Height = 12
        };
        panel.Border.LineStyle = LineStyle.Double;
        panel.Border.Thickness = new Thickness(2);

        // Content area larger than the 50x12 viewport so scrolling has room to move
        panel.SetContentSize(new Size(50, 40));
        panel.ViewportSettings |= ViewportSettingsFlags.HasVerticalScrollBar;

        panel.MouseEvent += (_, e) =>
        {
            if (e.Flags.HasFlag(MouseFlags.WheeledUp))
            {
                panel.ScrollVertical(-3);
                e.Handled = true;
            }
            else if (e.Flags.HasFlag(MouseFlags.WheeledDown))
            {
                panel.ScrollVertical(3);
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
            panel.Add(buttons[i]);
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
            window.Remove(panel);
        };

        panel.Add(escape, title);
        return panel;

    }
}

