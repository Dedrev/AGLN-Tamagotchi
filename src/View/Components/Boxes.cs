using System.Drawing;
using Terminal.Gui.Views;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Drawing;
using Terminal.Gui.Input;
using AGLN_Tamagotchi.Model;
using AGLN_Tamagotchi.Controller;

namespace AGLN_Tamagotchi.Views.Components.Boxes;

public class Stats : View
{
    public Stats(Window window, Model.Tamagotchi tamagotchi)
    {

        this.Border.LineStyle = LineStyle.Double;
        this.Border.Thickness = new Thickness(2);

        Label title = new()
        {
            X = Pos.Center(),
            Y = 0,
            CanFocus = false,
            Text = $"{tamagotchi.name} | Level: {tamagotchi.level}",
        };

        Dictionary<string, string> values = new()
        {
            ["Status"] = tamagotchi.passiveEffects.ToString(),
            ["Leben"] = tamagotchi.health.ToString(),
            ["Hunger"] = tamagotchi.hunger.ToString(),
            ["Betrunkenheit"] = tamagotchi.drunkness.ToString(),
            ["Muedigkeit"] = tamagotchi.sleepyness.ToString(),
            ["Happiness"] = tamagotchi.happiness.ToString(),
            ["ElemenType"] = tamagotchi.elementType.ToString(),
            ["Stearke"] = tamagotchi.strength.ToString(),
            ["Verteidigung"] = tamagotchi.defense.ToString(),
            ["Glueck"] = tamagotchi.luck.ToString(),
        };

        int i = 0;
        foreach (string label in values.Keys)
        {
            this.Add(new Label()
            {
                Text = $"{label}: {values[label]}",
                X = 0,
                Y = i + 1,
                CanFocus = false,
            });
            i++;
        }

        this.Add(title);
    }

    public static Stats createStandardStats(Window window, Model.Tamagotchi tamagotchi)
    {
        return new(window, tamagotchi)
        {
            X = 2,
            Y = 0,
            Width = Dim.Auto(),
            Height = Dim.Auto(),
            CanFocus = true,
        };
    }
}

public class InventoryBox : View
{

    public InventoryBox(Window window, Button[] buttons, View parent, int margin = 2)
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
            parent.Enabled = true;
        };

        this.Add(escape, title);
    }

    public static InventoryBox createStandardInventory(Window window, Button[] buttons, View parent, int margin = 2)
    {
        return new(window, buttons, parent, margin)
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
    public SelectBox(ViewRouter router, Button[] buttons, int margin = 2)
    {
        this.Border.LineStyle = LineStyle.Double;
        this.Border.Thickness = new Thickness(2);

        int lastPlace = 0;

        for (int i = 0; i < buttons.Length; i++)
        {
            lastPlace = i + i;
            buttons[i].Y = lastPlace;
            buttons[i].X = margin;
            this.Add(buttons[i]);
        }
    }

    public static SelectBox createStdSelectBox(ViewRouter router, Button[] buttons, int margin = 2)
    {
        return new(router, buttons, margin)
        {
            X = Pos.Left(router),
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
