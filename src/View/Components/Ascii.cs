using Terminal.Gui.Views;
using System.ComponentModel.DataAnnotations.Schema;
using Terminal.Gui.App;

namespace AGLN_Tamagotchi.Views.Components;

public class Ascii
{
    public static string getAscii(string type, string name)
    {
        string artPath = Path.Combine(AppContext.BaseDirectory, "src", "Assets", type, name);
        return File.ReadAllText(artPath);
    }

    public static string getRandomAscii()
    {
        string artPath = Path.Combine(AppContext.BaseDirectory, "src", "Assets", "Tamagotchi");
        string[] artFiles = Directory.GetFiles(artPath);
        return getAscii("Tamagotchi", artFiles[Random.Shared.Next(0, artFiles.Length - 1)]);
    }
}
