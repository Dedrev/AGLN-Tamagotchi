using Terminal.Gui.Views;
namespace AGLN_Tamagotchi.Views.Components;

public class Ascii : Label
{
    public Ascii(string type, string name)
    {
        string artPath = Path.Combine(AppContext.BaseDirectory, "src", "Assets", type, name);
        this.Text = File.ReadAllText(artPath);
    }
}
