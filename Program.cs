using System;
using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

internal class Program : TestView
{
    private static void Main(string[] args)
    {
        using IApplication app = Application.Create();
        app.Init();

        using TestView window = new()
        {
            Title = "Greeting App (Esc to quit)",
            X = 0,
            Y = 0,
            Width = Dim.Fill(),
            Height = Dim.Fill()
        };

        window.render();

        app.Run(window);
    }
}


public class TestView : Window
{
    public void render()
    {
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
            Y = Pos.Bottom(statusLabel) + 2
        };

        greetButton.Accepted += (_, _) =>
        {
            string name = string.IsNullOrWhiteSpace(nameInput.Text) ? "developer" : nameInput.Text;
            statusLabel.Text = $"Hello, {name}!";
        };


        this.Add(nameLabel, nameInput, statusLabel, this.greetButton());
    }

    private Button greetButton()
    {

        return greetButton;
    }
}
