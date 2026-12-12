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
}

