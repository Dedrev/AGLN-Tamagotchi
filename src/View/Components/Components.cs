using Terminal.Gui.Views;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Drawing;

namespace AGLN_Tamagotchi.Views.Components;

public class Boxes
{
    public static View textBox(Window window)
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
            buttons[i].Y = i + i * 2;
            buttons[i].X = margin;
            view.Add(buttons[i]);
        }

        return view;
    }
}

