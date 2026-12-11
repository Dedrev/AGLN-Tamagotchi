using Terminal.Gui.Views;
using Terminal.Gui.ViewBase;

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

        Label nameLabel = new()
        {
            Text = "Your name:",
            X = 2,
            Y = 2
        };

        TextField nameInput = new()
        {
            X = Pos.Right(nameLabel) + 1,
            Y = Pos.Top(nameLabel),
            Width = Dim.Fill(2)
        };

        Label statusLabel = new()
        {
            Text = "Enter your name and press Greet.",
            X = 2,
            Y = Pos.Bottom(nameLabel) + 2
        };

        Button greetButton = new()
        {
            Text = "Greet",
            X = Pos.Center(),
            Y = Pos.Bottom(statusLabel),
        };

        greetButton.Accepted += (_, _) =>
        {
            string name = string.IsNullOrWhiteSpace(nameInput.Text) ? "developer" : nameInput.Text;
            statusLabel.Text = $"Hello, {name}!";
        };

        window.Add(nameLabel, nameInput, statusLabel, greetButton);
        return window;
    }
}
